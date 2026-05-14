using PlagiarismChecker.Application.Specifications;
using Microsoft.Extensions.Caching.Memory;

namespace PlagiarismChecker.Application
{
    public class PlagiarismService : IPlagiarismService
    {
        private readonly IPlagiarismRepository _repository;
        private readonly IMemoryCache _cache;

        public PlagiarismService(IPlagiarismRepository repository, IMemoryCache cache = null)
        {
            _repository = repository;
            _cache = cache;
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

        public async Task ImportDataAsync(List<LabWork> labs)
        {
            await _repository.BulkInsertLabsAsync(labs);
        }

        public async Task<List<LabWork>> GetDataForExportAsync()
        {
            return await _repository.GetLabsForExportAsync();
        }

        public async Task<double> CheckPlagiarismAsync(string codeContent)
        {
            string cacheKey = $"plagiarism_{codeContent.GetHashCode()}";

            if (_cache?.TryGetValue(cacheKey, out double cachedResult) == true)
            {
                return cachedResult;
            }

            double result = await PerformHeavyAnalysisAsync(codeContent);

            _cache.Set(cacheKey, result, TimeSpan.FromMinutes(30));

            return result;
        }

        private async Task<double> PerformHeavyAnalysisAsync(string code)
        {
            var spec = new AllLabsSpecification();
            var allLabs = await _repository.ListAsync(spec);
            double maxSimilarity = 0;

            foreach (var lab in allLabs)
            {
                var current = CalculateSimilarity(code, lab.CodeContent);
                if (current > maxSimilarity)
                    maxSimilarity = current;
            }

            return maxSimilarity;
        }
    }
}