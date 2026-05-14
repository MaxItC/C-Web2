public interface IPlagiarismService
{
    double CalculateSimilarity(string source, string target);
    Task<double> CheckPlagiarismAsync(string codeContent);
}