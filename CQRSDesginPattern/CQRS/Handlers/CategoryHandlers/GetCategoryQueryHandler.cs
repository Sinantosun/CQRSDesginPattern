using CQRSDesginPattern.CQRS.Results.CategoryResults;
using CQRSDesginPattern.Dal.Context;
using Microsoft.EntityFrameworkCore;

namespace CQRSDesginPattern.CQRS.Handlers.CategoryHandlers
{
    public class GetCategoryQueryHandler(AppDbContext _context)
    {
        public async Task<List<GetCategoryQueryResult>> Handle()
        {
            return await  _context.Categories.Select(t => new GetCategoryQueryResult
            {
                Id = t.Id,
                Name = t.Name,
            }).ToListAsync();
        }
    }
}
