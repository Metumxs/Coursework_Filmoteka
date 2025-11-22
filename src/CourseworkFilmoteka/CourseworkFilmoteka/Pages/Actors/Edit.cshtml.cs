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

        public string OriginalName { get; set; } = "";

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

            OriginalName = actor.FullName;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Перевірка на дублікат
            if (Actor != null && !string.IsNullOrEmpty(Actor.FullName))
            {
                var existingActor = await _context.Actors
                    .FirstOrDefaultAsync(a => a.FullName.ToLower() == Actor.FullName.ToLower()
                                           && a.ActorId != Actor.ActorId);

                if (existingActor != null)
                {
                    ModelState.AddModelError("Actor.FullName", "Актор з таким ім'ям вже існує!");

                    // ВІДНОВЛЮЄМО ОРИГІНАЛЬНЕ ІМ'Я ДЛЯ ЗАГОЛОВКА
                    // Бо зараз в 'Actor.FullName' лежить те, що ввів користувач (дублікат).
                    // Нам треба дістати з бази те, що було раніше.
                    var originalActorFromDb = await _context.Actors
                        .AsNoTracking()
                        .FirstOrDefaultAsync(a => a.ActorId == Actor.ActorId);

                    if (originalActorFromDb != null)
                    {
                        OriginalName = originalActorFromDb.FullName;
                    }

                    return Page();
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