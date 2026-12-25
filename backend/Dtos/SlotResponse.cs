namespace backend.Dtos;

/// <summary>Ответ сервера по слоту консультации.</summary>
public class SlotResponse
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public DateTime DateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int DisciplineId { get; set; }
    public int TeacherId { get; set; }
    public int? StudentId { get; set; }
}
