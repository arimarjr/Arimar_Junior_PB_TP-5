using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SaberOnline.Data;

namespace SaberOnline.Pages
{
    public class IndexModel : PageModel
    {
        private readonly SaberOnlineContext _context;

        public IndexModel(SaberOnlineContext context)
        {
            _context = context;
        }

        public int TotalAlunos { get; set; }

        public int TotalCursos { get; set; }

        public int MatriculasEmAndamento { get; set; }

        public int AlunosNaFila { get; set; }

        public async Task OnGetAsync()
        {
            TotalAlunos = await _context.Alunos.CountAsync();
            TotalCursos = await _context.Cursos.CountAsync();
            MatriculasEmAndamento = await _context.Matriculas.CountAsync(m => m.Situacao == "Cursando");
            AlunosNaFila = await _context.ListasEspera.CountAsync();
        }
    }
}
