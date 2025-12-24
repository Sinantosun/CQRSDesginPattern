using CQRSDesginPattern.CQRS.Queries.CategoryQueries;
using CQRSDesginPattern.CQRS.Results.CategoryResults;
using CQRSDesginPattern.Dal.Context;

namespace CQRSDesginPattern.CQRS.Handlers.CategoryHandlers
{
    public class GetCategoryByIdQueryHandler(AppDbContext _context)
    {
        public async Task<GetCategoryByIdQueryResult> Handle(GetCategoryByIdQuery query)
        {
            var value = await _context.Categories.FindAsync(query.Id);
            return new GetCategoryByIdQueryResult
            {
                Id = value.Id,
                Name = value.Name
            };
        }
    }
}
