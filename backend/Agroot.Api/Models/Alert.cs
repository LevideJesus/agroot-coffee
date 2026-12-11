using System.ComponentModel.DataAnnotations;
namespace Agroot.Api.Models;

public class Alert
{
    public int Id { get; set; }

    public int ReadingId { get; set; }

    public Reading? Reading { get; set; }

    [MaxLength(200)]
    public required string Message { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
