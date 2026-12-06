namespace backend.Dtos;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Тело PATCH /api/slots/{id}/student — запись студента на слот (ЛР2: studentId).
/// </summary>
public class BookSlotRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "studentId: целое число больше нуля")]
    public int StudentId { get; set; }
}
