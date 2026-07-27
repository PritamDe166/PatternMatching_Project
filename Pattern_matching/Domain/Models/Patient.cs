
namespace Pattern_matching.Domain.Models;

public class Patient
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public int Age { get; init; }
    public bool IsActive { get; init; } = true;
}
