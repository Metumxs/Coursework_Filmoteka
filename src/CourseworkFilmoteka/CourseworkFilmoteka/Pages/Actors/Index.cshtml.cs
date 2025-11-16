using CourseworkFilmoteka.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourseworkFilmoteka.Pages.Actors
{
    public class IndexModel : PageModel
    {
        private readonly FilmotekaContext _context;

        public IndexModel(FilmotekaContext context)
        {
            _context = context;
        }

        public IList<Actor> Actors { get; set; } = new List<Actor>();

        // Отримуємо всіх акторів з БД
        public async Task OnGetAsync()
        {
            Actors = await _context.Actors.ToListAsync();
        }
    }
}