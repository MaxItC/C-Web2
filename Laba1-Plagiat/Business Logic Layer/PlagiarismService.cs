public class PlagiarismService : IPlagiarismService
{
    public double CalculateSimilarity(string source, string target)
    {
        if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(target)) return 0;

        var sourceWords = source.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(w => w.ToLower()).ToList();
        var targetWords = target.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(w => w.ToLower()).ToList();

        var commonWords = sourceWords.Intersect(targetWords).Count();

        double similarity = (double)commonWords / sourceWords.Count * 100;
        return Math.Round(similarity, 2);
    }
}