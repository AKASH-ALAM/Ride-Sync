using System.ComponentModel.DataAnnotations;
using RideSync.Domain.Entities;

namespace RideSync.Web.Models.ViewModels;

/// Registration form model. Single responsibility: the register view's input shape + validation annotations.
public class RegisterVm
{
    [Required] public string Name { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, MinLength(6)] public string Password { get; set; } = "";
    [Required] public string Role { get; set; } = Roles.Rider;
    [Display(Name = "Vehicle number (drivers)")] public string? VehicleNumber { get; set; }
    [Display(Name = "Vehicle type (drivers)")] public string? VehicleType { get; set; } = "car";
}
