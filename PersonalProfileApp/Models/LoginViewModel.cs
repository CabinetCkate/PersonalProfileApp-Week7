using System.ComponentModel.DataAnnotations;

namespace PersonalProfileApp.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Электрондық пошта міндетті")]
    [EmailAddress(ErrorMessage = "Электрондық пошта пішімі дұрыс емес")]
    [Display(Name = "Электрондық пошта")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөз міндетті")]
    [DataType(DataType.Password)]
    [Display(Name = "Құпиясөз")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Мені есте сақтау")]
    public bool RememberMe { get; set; }
}
