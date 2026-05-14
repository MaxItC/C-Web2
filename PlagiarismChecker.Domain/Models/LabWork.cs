using System.ComponentModel.DataAnnotations;

public class LabWork
{
    [Key]
    public Guid Id { get; set; }
    public string StudentId { get; set; }
    public string Title { get; set; }
    public string CodeContent { get; set; }
    public DateTime UploadDate { get; set; } = DateTime.UtcNow;

    public virtual ICollection<PlagiarismReport> PlagiarismReports { get; set; } = new List<PlagiarismReport>();
}