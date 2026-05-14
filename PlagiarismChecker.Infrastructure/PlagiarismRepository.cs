using Ardalis.Specification;
using Microsoft.EntityFrameworkCore;
using PlagiarismChecker.Application;
using Ardalis.Specification.EntityFrameworkCore;

namespace PlagiarismChecker.Infrastructure.Repositories
{
    public class PlagiarismRepository : IPlagiarismRepository
    {
        private readonly ApplicationDbContext _context;

        public PlagiarismRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<LabWork>> GetAllLabsAsync()
        {
            return await _context.LabWorks.ToListAsync();
        }

        public async Task<List<LabWork>> ListAsync(ISpecification<LabWork> spec)
        {
            return await SpecificationEvaluator.Default.GetQuery(_context.LabWorks.AsQueryable(), spec).ToListAsync();
        }
    }
}