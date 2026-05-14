
using Ardalis.Specification;

namespace PlagiarismChecker.Application
{
    public interface IPlagiarismRepository
    {
        Task<List<LabWork>> GetAllLabsAsync();
        Task<List<LabWork>> ListAsync(ISpecification<LabWork> spec);

    }


}