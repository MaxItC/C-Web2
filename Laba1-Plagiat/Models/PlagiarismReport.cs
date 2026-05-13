using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

public class PlagiarismReport
{
    [Key]
    public Guid Id { get; set; }
    public Guid TargetLabId { get; set; }
    public double SimilarityPercentage { get; set; }
    public string AnalysisDetails { get; set; }

    [JsonIgnore]
    [ForeignKey("TargetLabId")]
    public virtual LabWork LabWork { get; set; }
}