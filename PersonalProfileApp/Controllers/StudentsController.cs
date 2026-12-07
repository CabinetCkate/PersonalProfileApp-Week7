using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalProfileApp.Data;
using PersonalProfileApp.Models;
using PersonalProfileApp.Services;

namespace PersonalProfileApp.Controllers;

[Authorize(Roles = IdentitySeed.StudentRole + "," + IdentitySeed.AdminRole)]
public class StudentsController(
    ApplicationDbContext context,
    IImageUploadService imageUploadService,
    IWebHostEnvironment environment) : Controller
{
    private const int PageSize = 5;
    private const long MaxUploadRequestSize = 3 * 1024 * 1024;

    public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
    {
        pageNumber = Math.Max(pageNumber, 1);
        searchString = searchString?.Trim();

        IQueryable<Student> studentsQuery = context.Students.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(searchString))
        {
            studentsQuery = studentsQuery.Where(s =>
                s.FirstName.Contains(searchString) ||
                s.LastName.Contains(searchString) ||
                s.Specialty.Contains(searchString));
        }

        var totalCount = await studentsQuery.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
        if (totalPages == 0)
        {
            totalPages = 1;
        }

        if (pageNumber > totalPages)
        {
            pageNumber = totalPages;
        }

        var students = await studentsQuery
            .OrderBy(s => s.Id)
            .Skip((pageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var viewModel = new StudentListViewModel
        {
            Students = students,
            SearchString = searchString,
            PageNumber = pageNumber,
            TotalPages = totalPages,
            HasPreviousPage = pageNumber > 1,
            HasNextPage = pageNumber < totalPages
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var student = await context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id.Value);

        return student is null ? NotFound() : View(student);
    }

    [Authorize(Roles = IdentitySeed.AdminRole)]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [Authorize(Roles = IdentitySeed.AdminRole)]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxUploadRequestSize)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxUploadRequestSize)]
    public async Task<IActionResult> Create(Student student, IFormFile? profileImage, CancellationToken cancellationToken)
    {
        if (profileImage is not null)
        {
            var validation = await imageUploadService.ValidateAsync(profileImage, cancellationToken);
            if (!validation.IsValid)
            {
                ModelState.AddModelError("ProfileImage", validation.Error ?? "Жарамсыз сурет.");
            }
        }

        if (!ModelState.IsValid)
        {
            if (profileImage is not null)
            {
                ViewData["ProfileImageFileName"] = profileImage.FileName;
            }
            return View(student);
        }

        string? uploadedImagePath = null;
        if (profileImage is not null)
        {
            uploadedImagePath = await imageUploadService.SaveAsync(
                profileImage,
                environment.WebRootPath,
                cancellationToken);
            student.ProfileImagePath = uploadedImagePath;
        }

        context.Add(student);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            imageUploadService.Delete(uploadedImagePath, environment.WebRootPath);
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = IdentitySeed.AdminRole)]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var student = await context.Students.FindAsync(id.Value);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost]
    [Authorize(Roles = IdentitySeed.AdminRole)]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxUploadRequestSize)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxUploadRequestSize)]
    public async Task<IActionResult> Edit(int id, Student student, IFormFile? profileImage, CancellationToken cancellationToken)
    {
        if (id != student.Id)
        {
            return NotFound();
        }

        var existing = await context.Students.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        if (profileImage is not null)
        {
            var validation = await imageUploadService.ValidateAsync(profileImage, cancellationToken);
            if (!validation.IsValid)
            {
                ModelState.AddModelError("ProfileImage", validation.Error ?? "Жарамсыз сурет.");
            }
        }

        if (!ModelState.IsValid)
        {
            student.ProfileImagePath = existing.ProfileImagePath;
            if (profileImage is not null)
            {
                ViewData["ProfileImageFileName"] = profileImage.FileName;
            }
            return View(student);
        }

        var oldImagePath = existing.ProfileImagePath;
        existing.FirstName = student.FirstName;
        existing.LastName = student.LastName;
        existing.Specialty = student.Specialty;

        string? uploadedImagePath = null;
        if (profileImage is not null)
        {
            uploadedImagePath = await imageUploadService.SaveAsync(
                profileImage,
                environment.WebRootPath,
                cancellationToken);
            existing.ProfileImagePath = uploadedImagePath;
        }

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            imageUploadService.Delete(uploadedImagePath, environment.WebRootPath);
            throw;
        }

        if (profileImage is not null)
        {
            imageUploadService.Delete(oldImagePath, environment.WebRootPath);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = IdentitySeed.AdminRole)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await context.Students.FindAsync(id);
        if (student is null)
        {
            return NotFound();
        }

        var oldImagePath = student.ProfileImagePath;
        context.Students.Remove(student);
        await context.SaveChangesAsync();
        imageUploadService.Delete(oldImagePath, environment.WebRootPath);
        return RedirectToAction(nameof(Index));
    }
}
