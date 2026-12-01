using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SaberOnline.Data;
using SaberOnline.Models;
using SaberOnline.Services;

namespace SaberOnline.Pages.Matriculas
{
    public class DetalhesModel : PageModel
    {
        private readonly SaberOnlineContext _context;
        private readonly MatriculaService _service;

        public DetalhesModel(SaberOnlineContext context, MatriculaService service)
        {
            _context = context;
            _service = service;
        }

        public Matricula Matricula { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var matricula = await _context.Matriculas
                .Include(m => m.Aluno)
                .Include(m => m.Curso)
                .Include(m => m.Certificado)
                .Include(m => m.Avaliacao)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (matricula == null)
            {
                return NotFound();
            }

            Matricula = matricula;
            return Page();
        }

        public async Task<IActionResult> OnPostPagarAsync(int id)
        {
            MostrarResultado(await _service.ConfirmarPagamentoAsync(id));
            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostConcluirAsync(int id)
        {
            MostrarResultado(await _service.ConcluirMatriculaAsync(id));
            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostCancelarAsync(int id)
        {
            MostrarResultado(await _service.CancelarMatriculaAsync(id));
            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostCertificadoAsync(int id)
        {
            MostrarResultado(await _service.EmitirCertificadoAsync(id));
            return RedirectToPage(new { id });
        }

        private void MostrarResultado(ResultadoOperacao resultado)
        {
            if (resultado.Sucesso)
            {
                TempData["Mensagem"] = resultado.Mensagem;
            }
            else
            {
                TempData["Erro"] = resultado.Mensagem;
            }
        }
    }
}
