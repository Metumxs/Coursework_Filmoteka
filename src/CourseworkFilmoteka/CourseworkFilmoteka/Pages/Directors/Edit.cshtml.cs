using CourseworkFilmoteka.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourseworkFilmoteka.Pages.Directors
{
    public class EditModel : PageModel
    {
        private readonly FilmotekaContext _context;

        public EditModel(FilmotekaContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Director Director { get; set; } = default!;

        public string OriginalName { get; set; } = "";

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var director = await _context.Directors.FirstOrDefaultAsync(m => m.DirectorId == id);

            if (director == null)
            {
                return NotFound();
            }

            Director = director;

            OriginalName = director.FullName;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (Director != null && !string.IsNullOrEmpty(Director.FullName))
            {
                var existingDirector = await _context.Directors
                    .FirstOrDefaultAsync(d => d.FullName.ToLower() == Director.FullName.ToLower()
                                           && d.DirectorId != Director.DirectorId);

                if (existingDirector != null)
                {
                    ModelState.AddModelError("Director.FullName", "Режисер з таким ім'ям вже існує!");

                    var originalDirectorFromDb = await _context.Directors
                        .AsNoTracking()
                        .FirstOrDefaultAsync(d => d.DirectorId == Director.DirectorId);

                    if (originalDirectorFromDb != null)
                    {
                        OriginalName = originalDirectorFromDb.FullName;
                    }

                        return Page();
                }
            }

            _context.Update(Director);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Directors.Any(e => e.DirectorId == Director.DirectorId))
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