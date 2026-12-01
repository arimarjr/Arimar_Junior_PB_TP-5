using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SaberOnline.Data;
using SaberOnline.Models;

namespace SaberOnline.Pages.Cursos
{
    public class IndexModel : PageModel
    {
        private readonly SaberOnlineContext _context;

        public IndexModel(SaberOnlineContext context)
        {
            _context = context;
        }

        public List<Curso> Cursos { get; set; } = new List<Curso>();

        public async Task OnGetAsync()
        {
            Cursos = await _context.Cursos.OrderBy(c => c.Nome).ToListAsync();
        }
    }
}
