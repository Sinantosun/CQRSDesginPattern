using CQRSDesginPattern.CQRS.Commands.CategoryCommands;
using CQRSDesginPattern.Dal.Context;
using CQRSDesginPattern.Dal.Entites;

namespace CQRSDesginPattern.CQRS.Handlers.CategoryHandlers
{
    public class UpdateCategoryCommandHandler(AppDbContext _context)
    {
        public async Task Handle(UpdateCategoryCommand command)
        {
            var value = await _context.Categories.FindAsync(command.Id);
            if (value is not Category)
                return;

            value.Name = command.Name;
            _context.Update(value);
            await _context.SaveChangesAsync();
        }
    }
}
