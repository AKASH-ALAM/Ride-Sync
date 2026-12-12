using System.ComponentModel.DataAnnotations;

namespace RideSync.Web.Models.ViewModels;

/// Login form model. Single responsibility: the login view's input shape + validation annotations.
public class LoginVm
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}
