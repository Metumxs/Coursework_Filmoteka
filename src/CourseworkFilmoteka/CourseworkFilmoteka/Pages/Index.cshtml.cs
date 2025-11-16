using CourseworkFilmoteka.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourseworkFilmoteka.Pages
{
    public class IndexModel : PageModel
    {
        private readonly FilmotekaContext _context;

        public IndexModel(FilmotekaContext context)
        {
            _context = context;
        }

        public IList<Movie> Movies { get; set; } = new List<Movie>();

        public async Task OnGetAsync()
        {
            // Ми просимо EF Core негайно завантажити (Include)
            // всі пов'язані дані, щоб уникнути проблеми N+1.
            // .AsNoTracking() прискорює запити "лише для читання".
            Movies = await _context.Movies
                .Include(m => m.Directors) // Завантажити пов'язаних режисерів
                .Include(m => m.Actors)    // Завантажити пов'язаних акторів
                .Include(m => m.Genres)    // Завантажити пов'язані жанри
                .AsNoTracking()
                .OrderByDescending(m => m.ViewDate) // Показуємо спочатку ті, що переглянуті останніми
                .ToListAsync();
        }
    }
}