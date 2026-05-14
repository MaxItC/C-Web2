using Ardalis.Specification;
using System.Collections;

namespace PlagiarismChecker.Application.Specifications
{
    public class AllLabsSpecification : Specification<LabWork>
    {
        public AllLabsSpecification()
        {
            Query.AsNoTracking();
        }
    }
}