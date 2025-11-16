using CourseworkFilmoteka.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CourseworkFilmoteka.Pages.Movies
{
    public class CreateModel : PageModel
    {
        private readonly FilmotekaContext _context;

        public CreateModel(FilmotekaContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Movie Movie { get; set; } = new();

        // Ці властивості будуть зберігати списки для <select>
        public SelectList DirectorsList { get; set; }
        public SelectList ActorsList { get; set; }
        public SelectList GenresList { get; set; }

        // Ці властивості будуть отримувати масиви обраних ID з M:N списків
        [BindProperty]
        public List<int>? SelectedActorsIds { get; set; } = new();
        [BindProperty]
        public List<int>? SelectedDirectorsIds { get; set; } = new();
        [BindProperty]
        public List<int>? SelectedGenresIds { get; set; } = new();


        // --- GET: Коли сторінка завантажується ---
        // Нам потрібно завантажити довідники, щоб показати їх у формі
        public async Task OnGetAsync()
        {
            // Завантажуємо списки з БД і сортуємо їх за алфавітом
            DirectorsList = new SelectList(await _context.Directors.OrderBy(d => d.FullName).ToListAsync(), "DirectorId", "FullName");
            ActorsList = new SelectList(await _context.Actors.OrderBy(a => a.FullName).ToListAsync(), "ActorId", "FullName");
            GenresList = new SelectList(await _context.Genres.OrderBy(g => g.Name).ToListAsync(), "GenreId", "Name");
        }

        // --- POST: Коли користувач натискає "Зберегти" ---
        public async Task<IActionResult> OnPostAsync()
        {
            // 1. Кастомна валідація M:N (списки)
            if (SelectedActorsIds == null || SelectedActorsIds.Count == 0)
            {
                ModelState.AddModelError("SelectedActorsIds", "Будь ласка, оберіть принаймні одного актора!");
            }
            if (SelectedDirectorsIds == null || SelectedDirectorsIds.Count == 0)
            {
                ModelState.AddModelError("SelectedDirectorsIds", "Будь ласка, оберіть принаймні одного режисера!");
            }
            if (SelectedGenresIds == null || SelectedGenresIds.Count == 0)
            {
                ModelState.AddModelError("SelectedGenresIds", "Будь ласка, оберіть принаймні один жанр!");
            }

            // 2. Кастомна валідація дати
            if (Movie.ViewDate.HasValue && Movie.ViewDate > DateOnly.FromDateTime(DateTime.UtcNow))
            {
                ModelState.AddModelError("Movie.ViewDate", "Дата перегляду не може бути у майбутньому!");
            }

            // Кастомна валідація дублікатів (Title + Year)
            // (Ми прибрали 'Movie.ReleaseYear.HasValue', щоб перевірка працювала і для NULL)
            if (!string.IsNullOrEmpty(Movie.Title))
            {
                var existingMovie = await _context.Movies
                    .FirstOrDefaultAsync(m => m.Title.ToLower() == Movie.Title.ToLower()
                                           && m.ReleaseYear == Movie.ReleaseYear);

                if (existingMovie != null)
                {
                    ModelState.AddModelError("Movie.Title", "Фільм з такою назвою та роком випуску вже існує!");
                }
            }

            // АВТОМАТИЧНА валідація (з [Range], [Required] у Movie.cs)
            if (!ModelState.IsValid)
            {
                await OnGetAsync(); // Перезавантажуємо списки
                return Page();
            }

            var newMovie = Movie;

            foreach (var actorId in SelectedActorsIds)
            {
                var actor = await _context.Actors.FindAsync(actorId);
                if (actor != null)
                    newMovie.Actors.Add(actor);
            }

            foreach (var directorId in SelectedDirectorsIds)
            {
                var director = await _context.Directors.FindAsync(directorId);
                if (director != null)
                    newMovie.Directors.Add(director);
            }

            foreach (var genreId in SelectedGenresIds)
            {
                var genre = await _context.Genres.FindAsync(genreId);
                if (genre != null)
                    newMovie.Genres.Add(genre);
            }

            _context.Movies.Add(newMovie);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                ModelState.AddModelError(string.Empty, $"Помилка збереження в БД. ({ex.Message})");
                await OnGetAsync();
                return Page();
            }

            return RedirectToPage("/Index");
        }
    }
}