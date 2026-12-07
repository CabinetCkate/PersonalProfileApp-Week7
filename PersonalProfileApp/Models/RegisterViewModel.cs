using System.ComponentModel.DataAnnotations;

namespace PersonalProfileApp.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Электрондық пошта міндетті")]
    [EmailAddress(ErrorMessage = "Электрондық пошта пішімі дұрыс емес")]
    [Display(Name = "Электрондық пошта")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөз міндетті")]
    [StringLength(100, ErrorMessage = "{0} ұзындығы кемінде {2} және ең көбі {1} таңба болуы керек.", MinimumLength = 6)]
    [DataType(DataType.Password)]
    [Display(Name = "Құпиясөз")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Құпиясөзді растау")]
    [Compare(nameof(Password), ErrorMessage = "Құпиясөздер сәйкес емес")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
