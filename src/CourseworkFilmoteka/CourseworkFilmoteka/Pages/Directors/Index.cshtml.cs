using CourseworkFilmoteka.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourseworkFilmoteka.Pages.Directors
{
    public class IndexModel : PageModel
    {
        private readonly FilmotekaContext _context;

        public IndexModel(FilmotekaContext context)
        {
            _context = context;
        }

        public IList<Director> Directors { get; set; } = new List<Director>();

        public async Task OnGetAsync()
        {
            Directors = await _context.Directors.ToListAsync();
        }
    }
}