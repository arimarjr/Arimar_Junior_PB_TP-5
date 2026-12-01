using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SaberOnline.Data;
using SaberOnline.Models;
using SaberOnline.Services;

namespace SaberOnline.Pages.Cursos
{
    public class ExcluirModel : PageModel
    {
        private readonly SaberOnlineContext _context;
        private readonly MatriculaService _service;

        public ExcluirModel(SaberOnlineContext context, MatriculaService service)
        {
            _context = context;
            _service = service;
        }

        public Curso Curso { get; set; } = new Curso();

        public string? MensagemErro { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var curso = await _context.Cursos.FindAsync(id);
            if (curso == null)
            {
                return NotFound();
            }

            Curso = curso;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var curso = await _context.Cursos.FindAsync(id);
            if (curso == null)
            {
                return NotFound();
            }

            Curso = curso;

            var resultado = await _service.ExcluirCursoAsync(id);

            if (!resultado.Sucesso)
            {
                MensagemErro = resultado.Mensagem;
                return Page();
            }

            TempData["Mensagem"] = resultado.Mensagem;
            return RedirectToPage("Index");
        }
    }
}
