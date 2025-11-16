using CourseworkFilmoteka.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourseworkFilmoteka.Pages.Genres
{
    public class IndexModel : PageModel
    {
        private readonly FilmotekaContext _context;

        public IndexModel(FilmotekaContext context)
        {
            _context = context;
        }

        public IList<Genre> Genres { get; set; } = new List<Genre>();

        public async Task OnGetAsync()
        {
            Genres = await _context.Genres.OrderBy(g => g.Name).ToListAsync();
        }
    }
}