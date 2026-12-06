namespace backend.Models;

/// <summary>
/// Дисциплина — справочник темы. В слоте хранится только DisciplineId,
/// название живёт здесь (3НФ, см. docs/lab-02-er.md).
/// </summary>
public class Discipline
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
