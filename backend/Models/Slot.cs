namespace backend.Models;

/// <summary>Слот консультации с временным интервалом и текстовым описанием.</summary>
public class Slot
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    // Дата и время начала консультации.
    public System.DateTime DateTime { get; set; }
    // Дата и время окончания консультации.
    public System.DateTime EndDateTime { get; set; }
    // Описание — пользовательский текст; клиент должен выводить его как текст, не HTML.
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "New";
    public int DisciplineId { get; set; }
    public int TeacherId { get; set; }
    public int? StudentId { get; set; }
    public System.DateTime CreatedAt { get; set; }
}
