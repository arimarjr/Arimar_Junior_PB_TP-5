using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SaberOnline.Data;
using SaberOnline.Models;
using SaberOnline.Services;

namespace SaberOnline.Pages.Alunos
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

        public Aluno Aluno { get; set; } = new Aluno();

        public string? MensagemErro { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var aluno = await _context.Alunos.FindAsync(id);
            if (aluno == null)
            {
                return NotFound();
            }

            Aluno = aluno;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var aluno = await _context.Alunos.FindAsync(id);
            if (aluno == null)
            {
                return NotFound();
            }

            Aluno = aluno;

            var resultado = await _service.ExcluirAlunoAsync(id);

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
