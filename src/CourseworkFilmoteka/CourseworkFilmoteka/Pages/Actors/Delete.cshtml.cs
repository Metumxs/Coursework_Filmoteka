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

        // --- НОВІ ВЛАСТИВОСТІ ---
        // 'CanBeDeleted' буде контролювати, чи показувати кнопку "Видалити"
        public bool CanBeDeleted { get; set; } = true;
        public int MovieCount { get; set; } = 0;
        // --- КІНЕЦЬ НОВИХ ВЛАСТИВОСТЕЙ ---


        // --- ОНОВЛЕНИЙ OnGetAsync ---
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Ми ПОВИННІ завантажити .Include(a => a.Movies),
            // щоб перевірити наявність зв'язків
            var actor = await _context.Actors
                .Include(a => a.Movies)
                .FirstOrDefaultAsync(m => m.ActorId == id);

            if (actor == null)
            {
                return NotFound();
            }

            Actor = actor;

            // Перевіряємо, чи цей актор пов'язаний хоч з одним фільмом
            if (Actor.Movies.Count > 0)
            {
                // Якщо так, видаляти не можна
                CanBeDeleted = false;
                MovieCount = Actor.Movies.Count;
            }

            return Page();
        }


        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Знаходимо актора, знову включаючи Movies для повторної перевірки
            var actor = await _context.Actors
                .Include(a => a.Movies)
                .FirstOrDefaultAsync(a => a.ActorId == id);

            if (actor == null)
            {
                return NotFound();
            }

            Actor = actor;

            // Повторна перевірка на випадок, якщо щось змінилося
            if (Actor.Movies.Count > 0)
            {
                // Це не повинно статися, якщо кнопка була схована,
                // але це захист від прямих POST-запитів.
                ModelState.AddModelError(string.Empty, $"Неможливо видалити актора, оскільки він пов'язаний з {Actor.Movies.Count} фільмами.");

                // Перезаповнюємо дані для сторінки
                CanBeDeleted = false;
                MovieCount = Actor.Movies.Count;
                return Page();
            }

            _context.Actors.Remove(Actor);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}