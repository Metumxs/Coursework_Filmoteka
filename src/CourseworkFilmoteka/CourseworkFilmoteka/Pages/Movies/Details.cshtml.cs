using CourseworkFilmoteka.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourseworkFilmoteka.Pages.Movies
{
    public class DetailsModel : PageModel
    {
        private readonly FilmotekaContext _context;

        public DetailsModel(FilmotekaContext context)
        {
            _context = context;
        }

        // Властивість для зберігання нашого фільму
        public Movie Movie { get; set; } = default!;

        // OnGet завантажує один фільм за 'id' з URL
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Використовуємо .Include()
            // щоб завантажити ВСІ пов'язані дані для цього ОДНОГО фільму.
            var movie = await _context.Movies
                .Include(m => m.Directors)
                .Include(m => m.Actors)
                .Include(m => m.Genres)
                .AsNoTracking() // Оптимізація, бо ми тільки читаємо
                .FirstOrDefaultAsync(m => m.MovieId == id);

            if (movie == null)
            {
                return NotFound(); // Якщо фільм з таким id не знайдено
            }

            Movie = movie;
            return Page();
        }
    }
}