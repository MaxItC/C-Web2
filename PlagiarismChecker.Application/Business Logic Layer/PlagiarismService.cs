using PlagiarismChecker.Application.Specifications;

namespace PlagiarismChecker.Application
{
    public class PlagiarismService : IPlagiarismService
    {
        private readonly IPlagiarismRepository _repository;

        public PlagiarismService(IPlagiarismRepository repository)
        {
            _repository = repository;
        }

        public async Task<double> CheckUserSubmissionAsync(string uploadedCode)
        {

            var spec = new AllLabsSpecification();

            var allLabs = await _repository.ListAsync(spec);



            double maxSimilarity = 0;
            foreach (var lab in allLabs)
            {
                var current = CalculateSimilarity(uploadedCode, lab.CodeContent);
                if (current > maxSimilarity) maxSimilarity = current;
            }
            return maxSimilarity;
        }

        public double CalculateSimilarity(string source, string target)
        {
            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(target)) return 0;

            var sourceWords = source.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                                    .Select(w => w.ToLower()).ToList();
            var targetWords = target.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                                    .Select(w => w.ToLower()).ToList();

            if (sourceWords.Count == 0) return 0;

            var commonWords = sourceWords.Intersect(targetWords).Count();
            double similarity = (double)commonWords / sourceWords.Count * 100;
            return Math.Round(similarity, 2);
        }
    }
}