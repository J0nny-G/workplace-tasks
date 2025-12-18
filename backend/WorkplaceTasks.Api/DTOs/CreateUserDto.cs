using System.ComponentModel.DataAnnotations;
namespace WorkplaceTasks.Api.DTOs;

public class CreateUserDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = default!;

    [Required, MinLength(6)]
    public string Password { get; set; } = default!;

    [Required]
    public string Role { get; set; } = default!;
}
