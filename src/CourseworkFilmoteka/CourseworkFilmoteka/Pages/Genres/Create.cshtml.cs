using CourseworkFilmoteka.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourseworkFilmoteka.Pages.Genres
{
    public class CreateModel : PageModel
    {
        private readonly FilmotekaContext _context;

        public CreateModel(FilmotekaContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Genre Genre { get; set; } = new();

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Genre != null && !string.IsNullOrEmpty(Genre.Name))
            {
                var existingGenre = await _context.Genres
                    .FirstOrDefaultAsync(g => g.Name.ToLower() == Genre.Name.ToLower());

                if (existingGenre != null)
                {
                    ModelState.AddModelError("Genre.Name", "Жанр з такою назвою вже існує.");
                    return Page();
                }
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Genres.Add(Genre);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}