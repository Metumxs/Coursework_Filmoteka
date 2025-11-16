using CourseworkFilmoteka.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourseworkFilmoteka.Pages.Actors
{
    public class EditModel : PageModel
    {
        private readonly FilmotekaContext _context;

        public EditModel(FilmotekaContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Actor Actor { get; set; } = default!;

        // OnGet завантажує дані актора, якого ми хочемо редагувати
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Знаходимо актора в БД за його Id
            var actor = await _context.Actors.FirstOrDefaultAsync(m => m.ActorId == id);

            if (actor == null)
            {
                return NotFound();
            }

            Actor = actor;
            return Page();
        }

        // OnPost зберігає зміни
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Перевіряємо, чи не намагаємося ми перейменувати актора на ім'я, яке ВЖЕ існує
            // і належить ІНШОМУ актору (інший ActorId).
            if (Actor != null && !string.IsNullOrEmpty(Actor.FullName))
            {
                var existingActor = await _context.Actors
                    .FirstOrDefaultAsync(a => a.FullName.ToLower() == Actor.FullName.ToLower()
                                           && a.ActorId != Actor.ActorId);

                if (existingActor != null)
                {
                    ModelState.AddModelError("Actor.FullName", "Актор з таким ім'ям вже існує!");
                    return Page(); // Повертаємо сторінку, не зберігаючи
                }
            }

            _context.Update(Actor);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Actors.Any(e => e.ActorId == Actor.ActorId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }
    }
}