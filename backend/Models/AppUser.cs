namespace backend.Models;

/// <summary>
/// Пользователь системы: преподаватель (создаёт слоты)
/// или студент (записывается на них). Роль — Teacher / Student.
/// </summary>
public class AppUser
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
