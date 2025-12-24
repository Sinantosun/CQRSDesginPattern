using CQRSDesginPattern.CQRS.Commands.CategoryCommands;
using CQRSDesginPattern.Dal.Context;
using CQRSDesginPattern.Dal.Entites;

namespace CQRSDesginPattern.CQRS.Handlers.CategoryHandlers
{
    public class RemoveCategoryCommandHandler(AppDbContext _context)
    {
        public async Task Handle(RemoveCategoryCommand command)
        {
            var value = await _context.Categories.FindAsync(command.Id);
            if (value is not Category)
                return;

            _context.Categories.Remove(value);
            await _context.SaveChangesAsync();
        }
    }
}
