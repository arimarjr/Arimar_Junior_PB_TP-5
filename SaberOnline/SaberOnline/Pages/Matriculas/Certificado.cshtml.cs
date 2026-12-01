using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SaberOnline.Data;
using SaberOnline.Models;

namespace SaberOnline.Pages.Matriculas
{
    public class CertificadoModel : PageModel
    {
        private readonly SaberOnlineContext _context;

        public CertificadoModel(SaberOnlineContext context)
        {
            _context = context;
        }

        public Certificado? Certificado { get; set; }

        public async Task OnGetAsync(int id)
        {
            Certificado = await _context.Certificados
                .Include(c => c.Matricula)
                    .ThenInclude(m => m!.Aluno)
                .Include(c => c.Matricula)
                    .ThenInclude(m => m!.Curso)
                .FirstOrDefaultAsync(c => c.MatriculaId == id);
        }
    }
}
