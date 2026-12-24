using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace betterboxd_web.Models;

public class UserPhoto
{
    [Key]
    public string UserId { get; set; } = null!;
    public IdentityUser User { get; set; } = null!;

    public byte[] Data { get; set; } = null!;

    [StringLength(20)]
    public string ContentType { get; set; } = null!;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}