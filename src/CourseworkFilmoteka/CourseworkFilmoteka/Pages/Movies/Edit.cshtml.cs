using CourseworkFilmoteka.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CourseworkFilmoteka.Pages.Movies
{
    public class EditModel : PageModel
    {
        private readonly FilmotekaContext _context;

        public EditModel(FilmotekaContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Movie Movie { get; set; } = default!;

        public SelectList DirectorsList { get; set; }
        public SelectList ActorsList { get; set; }
        public SelectList GenresList { get; set; }

        [BindProperty]
        public List<int>? SelectedActorsIds { get; set; }
        [BindProperty]
        public List<int>? SelectedDirectorsIds { get; set; }
        [BindProperty]
        public List<int>? SelectedGenresIds { get; set; }


        // --- GET: Завантажуємо фільм та довідники ---
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // 1. Завантажуємо сам фільм ТА пов'язані з ним M:N колекції
            var movie = await _context.Movies
                .Include(m => m.Directors)
                .Include(m => m.Actors)
                .Include(m => m.Genres)
                .FirstOrDefaultAsync(m => m.MovieId == id);

            if (movie == null)
            {
                return NotFound();
            }

            Movie = movie;

            // 2. Завантажуємо ПОВНІ довідники для <select>
            DirectorsList = new SelectList(await _context.Directors.OrderBy(d => d.FullName).ToListAsync(), "DirectorId", "FullName");
            ActorsList = new SelectList(await _context.Actors.OrderBy(a => a.FullName).ToListAsync(), "ActorId", "FullName");
            GenresList = new SelectList(await _context.Genres.OrderBy(g => g.Name).ToListAsync(), "GenreId", "Name");

            // 3. Заповнюємо 'Selected...Ids' поточними зв'язками
            SelectedActorsIds = movie.Actors.Select(a => a.ActorId).ToList();
            SelectedDirectorsIds = movie.Directors.Select(d => d.DirectorId).ToList();
            SelectedGenresIds = movie.Genres.Select(g => g.GenreId).ToList();

            return Page();
        }

        // --- POST: Зберігаємо зміни ---
        public async Task<IActionResult> OnPostAsync(int id)
        {
            // --- ПОЧАТОК ВАЛІДАЦІЇ ---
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

            // 3. Кастомна валідація дублікатів (Title + Year), ІГНОРУЮЧИ САМОГО СЕБЕ
            if (!string.IsNullOrEmpty(Movie.Title))
            {
                var existingMovie = await _context.Movies
                    .FirstOrDefaultAsync(m => m.Title.ToLower() == Movie.Title.ToLower()
                                           && m.ReleaseYear == Movie.ReleaseYear
                                           && m.MovieId != id); // <-- Ключова відмінність від Create

                if (existingMovie != null)
                {
                    ModelState.AddModelError("Movie.Title", "Інший фільм з такою назвою та роком випуску вже існує!");
                }
            }

            // 4. АВТОМАТИЧНА валідація (з [Range], [Required] у Movie.cs)
            if (!ModelState.IsValid)
            {
                // Якщо валідація не пройдена, ми МУСИМО перезавантажити довідники
                await OnGetAsync(id);
                return Page();
            }
            // --- КІНЕЦЬ ВАЛІДАЦІЇ ---

            // --- ПОЧАТОК ЗБЕРЕЖЕННЯ ---
            // Знаходимо фільм, який ми редагуємо, ВЖЕ з його поточними M:N зв'язками
            var movieToUpdate = await _context.Movies
                .Include(m => m.Directors)
                .Include(m => m.Actors)
                .Include(m => m.Genres)
                .FirstOrDefaultAsync(m => m.MovieId == id);

            if (movieToUpdate == null)
            {
                return NotFound();
            }

            // 1. Оновлюємо "прості" властивості (Title, Year тощо)
            //    TryUpdateModelAsync - це безпечний спосіб оновити об'єкт
            //    даними з форми ([BindProperty] Movie)
            await TryUpdateModelAsync(
                movieToUpdate,
                "Movie", // Префікс властивості у формі
                m => m.Title, m => m.OriginalTitle, m => m.ReleaseYear, m => m.DurationMinutes,
                m => m.Description, m => m.PosterUrl, m => m.ViewDate, m => m.PersonalRating,
                m => m.PersonalComment);

            // 2. Оновлюємо M:N зв'язки (Найскладніша частина)
            //    Ми завантажуємо НОВІ списки з БД...
            var selectedActors = await _context.Actors.Where(a => SelectedActorsIds.Contains(a.ActorId)).ToListAsync();
            var selectedDirectors = await _context.Directors.Where(d => SelectedDirectorsIds.Contains(d.DirectorId)).ToListAsync();
            var selectedGenres = await _context.Genres.Where(g => SelectedGenresIds.Contains(g.GenreId)).ToListAsync();

            //    ... і просто ЗАМІНЮЄМО ними старі колекції.
            movieToUpdate.Actors = selectedActors;
            movieToUpdate.Directors = selectedDirectors;
            movieToUpdate.Genres = selectedGenres;

            try
            {
                // 3. EF Core автоматично побачить всі зміни (і в Movie,
                //    і в проміжних таблицях) і збереже їх.
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                ModelState.AddModelError(string.Empty, $"Помилка збереження в БД. ({ex.Message})");
                await OnGetAsync(id);
                return Page();
            }

            return RedirectToPage("/Index");
        }
    }
}