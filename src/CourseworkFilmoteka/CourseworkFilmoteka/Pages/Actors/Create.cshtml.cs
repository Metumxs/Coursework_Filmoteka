using CourseworkFilmoteka.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourseworkFilmoteka.Pages.Actors
{
    public class CreateModel : PageModel
    {
        private readonly FilmotekaContext _context;

        public CreateModel(FilmotekaContext context)
        {
            _context = context;
        }

        // [BindProperty] автоматично "прив'язує" дані з HTML-форми
        // до цієї властивості при POST-запиті
        [BindProperty]
        public Actor Actor { get; set; } = new();

        // OnGet показує порожню форму
        public IActionResult OnGet()
        {
            return Page();
        }

        // OnPost спрацьовує, коли форму надсилають
        public async Task<IActionResult> OnPostAsync()
        {
            // Перевіряємо, чи актор з таким ім'ям вже існує в базі
            if (Actor != null && !string.IsNullOrEmpty(Actor.FullName))
            {
                var existingActor = await _context.Actors
                    .FirstOrDefaultAsync(a => a.FullName.ToLower() == Actor.FullName.ToLower());

                if (existingActor != null)
                {
                    // Якщо він існує, додаємо помилку і повертаємо сторінку
                    ModelState.AddModelError("Actor.FullName", "Актор з таким ім'ям вже існує!");
                    return Page();
                }
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Actors.Add(Actor);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}