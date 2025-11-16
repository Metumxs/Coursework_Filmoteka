using CourseworkFilmoteka.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourseworkFilmoteka.Pages.Directors
{
    public class CreateModel : PageModel
    {
        private readonly FilmotekaContext _context;

        public CreateModel(FilmotekaContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Director Director { get; set; } = new();

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Director != null && !string.IsNullOrEmpty(Director.FullName))
            {
                var existingDirector = await _context.Directors
                    .FirstOrDefaultAsync(d => d.FullName.ToLower() == Director.FullName.ToLower());

                if (existingDirector != null)
                {
                    ModelState.AddModelError("Director.FullName", "Режисер з таким ім'ям вже існує!");
                    return Page();
                }
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Directors.Add(Director);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}