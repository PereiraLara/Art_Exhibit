using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Back_end.Application.DTOs.Evaluation;

public class EvaluationDTO
{
    public int Id { get; set; }
    public int Score { get; set; }
    public int UserId { get; set; }
    public int OeuvreId { get; set; }
    public DateTime Date { get; set; }
    public string? Comment { get; set; } = null;
}
