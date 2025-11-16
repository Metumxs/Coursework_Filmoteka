using CourseworkFilmoteka.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourseworkFilmoteka.Pages.Actors
{
    public class DeleteModel : PageModel
    {
        private readonly FilmotekaContext _context;

        public DeleteModel(FilmotekaContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Actor Actor { get; set; } = default!;

        // OnGet просто показує, ЩО ми видаляємо
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var actor = await _context.Actors.FirstOrDefaultAsync(m => m.ActorId == id);

            if (actor == null)
            {
                return NotFound();
            }

            Actor = actor;
            return Page();
        }

        // OnPost реально видаляє
        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Знаходимо актора
            var actor = await _context.Actors.FindAsync(id);
            if (actor != null)
            {
                Actor = actor;
                // Кажемо EF Core "видалити"
                _context.Actors.Remove(Actor);
                // Зберігаємо зміни (виконує DELETE)
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}