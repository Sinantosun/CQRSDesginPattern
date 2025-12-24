using CQRSDesginPattern.CQRS.Commands.CategoryCommands;
using CQRSDesginPattern.Dal.Context;
using CQRSDesginPattern.Dal.Entites;

namespace CQRSDesginPattern.CQRS.Handlers.CategoryHandlers
{
    public class CreateCategoryCommandHandler(AppDbContext _context)
    {
        public async Task Handle(CreateCategoryCommand command)
        {
            _context.Categories.Add(new Category
            {
                Name = command.Name
            });

            await _context.SaveChangesAsync();
        }
    }
}
