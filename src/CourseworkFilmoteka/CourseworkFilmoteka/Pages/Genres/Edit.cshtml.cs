using CourseworkFilmoteka.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourseworkFilmoteka.Pages.Genres
{
    public class EditModel : PageModel
    {
        private readonly FilmotekaContext _context;

        public EditModel(FilmotekaContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Genre Genre { get; set; } = default!;

        public string OriginalName { get; set; } = "";

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var genre = await _context.Genres.FirstOrDefaultAsync(m => m.GenreId == id);

            if (genre == null)
            {
                return NotFound();
            }

            Genre = genre;
            
            OriginalName = genre.Name;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (Genre != null && !string.IsNullOrEmpty(Genre.Name))
            {
                var existingGenre = await _context.Genres
                    .FirstOrDefaultAsync(g => g.Name.ToLower() == Genre.Name.ToLower()
                                           && g.GenreId != Genre.GenreId);

                if (existingGenre != null)
                {
                    ModelState.AddModelError("Genre.Name", "Жанр з такою назвою вже існує.");

                    var originalGenreFromDb = await _context.Genres
                        .AsNoTracking()
                        .FirstOrDefaultAsync(g => g.GenreId == Genre.GenreId);

                    if (originalGenreFromDb != null)
                    {
                        OriginalName = originalGenreFromDb.Name;
                    }

                        return Page();
                }
            }

            _context.Update(Genre);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Genres.Any(e => e.GenreId == Genre.GenreId))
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