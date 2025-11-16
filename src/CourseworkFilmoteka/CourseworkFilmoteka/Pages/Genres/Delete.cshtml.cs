using CourseworkFilmoteka.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourseworkFilmoteka.Pages.Genres
{
    public class DeleteModel : PageModel
    {
        private readonly FilmotekaContext _context;

        public DeleteModel(FilmotekaContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Genre Genre { get; set; } = default!;

        public bool CanBeDeleted { get; set; } = true;
        public int MovieCount { get; set; } = 0;


        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var genre = await _context.Genres
                .Include(g => g.Movies)
                .FirstOrDefaultAsync(m => m.GenreId == id);

            if (genre == null)
            {
                return NotFound();
            }

            Genre = genre;

            if (Genre.Movies.Count > 0)
            {
                CanBeDeleted = false;
                MovieCount = Genre.Movies.Count;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var genre = await _context.Genres
                .Include(g => g.Movies)
                .FirstOrDefaultAsync(g => g.GenreId == id);

            if (genre == null)
            {
                return NotFound();
            }

            Genre = genre;

            if (Genre.Movies.Count > 0)
            {
                ModelState.AddModelError(string.Empty, $"Неможливо видалити жанр, оскільки він пов'язаний з {Genre.Movies.Count} фільмами.");

                CanBeDeleted = false;
                MovieCount = Genre.Movies.Count;
                return Page();
            }

            _context.Genres.Remove(Genre);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}