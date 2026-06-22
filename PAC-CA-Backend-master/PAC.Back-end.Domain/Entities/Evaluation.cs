using PAC.Back_end.Domain.Entities;

public class Evaluation
{
    private Evaluation() { } // EF

    public Evaluation(int score, int userId, int oeuvreId, string? comment = null)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid userId.");

        if (oeuvreId <= 0)
            throw new ArgumentException("Invalid oeuvreId.");

        SetScore(score);

        UserId = userId;
        OeuvreId = oeuvreId;
        Date = DateTime.UtcNow;
        //Date = date;
        Comment = comment;
    }

    public int Id { get; private set; }

    public int Score { get; private set; }

    public int UserId { get; private set; }

    public int OeuvreId { get; private set; }

    public DateTime? Date { get; private set; }

    public string? Comment { get; private set; }

    // Navigation properties
    public User User { get; private set; } = null!;
    public Oeuvre Oeuvre { get; private set; } = null!;

    // ========================
    // Business Behavior
    // ========================

    public void ChangeScore(int score)
    {
        SetScore(score);
        Date = DateTime.UtcNow;
    }

    public void ChangeComment(string? comment)
    {
        Comment = comment;
        Date = DateTime.UtcNow;
    }


    //public void UpdateDate(DateTime newDate)
    //{
    //    Date = newDate;
    //}

    // ========================
    // Private Validation
    // ========================

    private void SetScore(int score)
    {
        if (score < 1 || score > 10)
            throw new InvalidOperationException("Score must be between 1 and 10.");

        Score = score;
    }
}
