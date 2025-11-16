using CourseworkFilmoteka.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourseworkFilmoteka.Pages.Directors
{
    public class DeleteModel : PageModel
    {
        private readonly FilmotekaContext _context;

        public DeleteModel(FilmotekaContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Director Director { get; set; } = default!;

        public bool CanBeDeleted { get; set; } = true;
        public int MovieCount { get; set; } = 0;


        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Ми ПОВИННІ завантажити .Include(d => d.Movies),
            // щоб перевірити наявність зв'язків
            var director = await _context.Directors
                .Include(d => d.Movies)
                .FirstOrDefaultAsync(m => m.DirectorId == id);

            if (director == null)
            {
                return NotFound();
            }

            Director = director;

            // Перевіряємо, чи цей режисер пов'язаний хоч з одним фільмом
            if (Director.Movies.Count > 0)
            {
                CanBeDeleted = false;
                MovieCount = Director.Movies.Count;
            }

            return Page();
        }


        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Знаходимо режисера, знову включаючи Movies для повторної перевірки
            var director = await _context.Directors
                .Include(d => d.Movies)
                .FirstOrDefaultAsync(d => d.DirectorId == id);

            if (director == null)
            {
                return NotFound();
            }

            Director = director;

            if (Director.Movies.Count > 0)
            {
                // Це не повинно статися, якщо кнопка була схована,
                // але це захист від прямих POST-запитів.
                ModelState.AddModelError(string.Empty, $"Неможливо видалити режисера, оскільки він пов'язаний з {Director.Movies.Count} фільмами.");

                CanBeDeleted = false;
                MovieCount = Director.Movies.Count;
                return Page();
            }

            _context.Directors.Remove(Director);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}