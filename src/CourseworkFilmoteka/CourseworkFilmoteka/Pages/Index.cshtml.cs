using CourseworkFilmoteka.Models;
using Microsoft.AspNetCore.Mvc; // Потрібно для [BindProperty]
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

        // --- Властивості для пошуку (SupportsGet = true дозволяє читати з URL) ---
        [BindProperty(SupportsGet = true)]
        public string? SearchTitle { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? SearchYear { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? MinRating { get; set; }
        // --- Кінець властивостей для пошуку ---

        public IList<Movie> Movies { get; set; } = new List<Movie>();

        public async Task OnGetAsync()
        {
            // Починаємо запит з повним завантаженням зв'язків
            var moviesQuery = _context.Movies
                .Include(m => m.Directors)
                .Include(m => m.Actors)
                .Include(m => m.Genres)
                .AsNoTracking()
                .AsQueryable(); // Перетворюємо на запит, щоб додавати фільтри

            // 1. Фільтр за назвою
            if (!string.IsNullOrEmpty(SearchTitle))
            {
                // Пошук без урахування регістру у назві або оригінальній назві
                moviesQuery = moviesQuery.Where(m => m.Title.ToLower().Contains(SearchTitle.ToLower()) || m.OriginalTitle!.ToLower().Contains(SearchTitle.ToLower()));
            }

            // 2. Фільтр за роком випуску
            if (SearchYear.HasValue)
            {
                moviesQuery = moviesQuery.Where(m => m.ReleaseYear == SearchYear.Value);
            }

            // 3. Фільтр за мінімальною оцінкою
            if (MinRating.HasValue)
            {
                moviesQuery = moviesQuery.Where(m => m.PersonalRating >= MinRating.Value);
            }

            // Фінальне виконання запиту (з сортуванням)
            Movies = await moviesQuery
                .OrderByDescending(m => m.ViewDate)
                .ToListAsync();
        }
    }
}