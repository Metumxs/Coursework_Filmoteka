using CourseworkFilmoteka.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourseworkFilmoteka.Pages.Movies
{
    public class DeleteModel : PageModel
    {
        private readonly FilmotekaContext _context;

        public DeleteModel(FilmotekaContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Movie Movie { get; set; } = default!;


        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Завантажуємо фільм з усіма пов'язаними даними для відображення
            var movie = await _context.Movies
                .Include(m => m.Directors)
                .Include(m => m.Actors)
                .Include(m => m.Genres)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.MovieId == id);

            if (movie == null)
            {
                return NotFound();
            }

            Movie = movie;
            return Page();
        }


        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // 1. Завантажуємо фільм разов з усіма його зв'язками
            var movie = await _context.Movies
                .Include(m => m.Actors)
                .Include(m => m.Directors)
                .Include(m => m.Genres)
                .FirstOrDefaultAsync(m => m.MovieId == id);

            if (movie != null)
            {
                Movie = movie;

                // 2. Явно видаляємо всі зв'язки у проміжних таблицях
                movie.Actors.Clear();
                movie.Directors.Clear();
                movie.Genres.Clear();

                // 3. Видаляємо сам фільм
                _context.Movies.Remove(Movie);

                // 4. Зберігаємо зміни. EF Core спочатку виконає 3 DELETE для проміжних
                //    таблиць, і ЛИШЕ ПОТІМ виконає DELETE для таблиці Movie.
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("/Index");
        }
    }
}