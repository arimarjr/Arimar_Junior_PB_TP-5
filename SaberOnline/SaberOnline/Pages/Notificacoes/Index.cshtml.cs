using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SaberOnline.Data;
using SaberOnline.Models;

namespace SaberOnline.Pages.Notificacoes
{
    public class IndexModel : PageModel
    {
        private readonly SaberOnlineContext _context;

        public IndexModel(SaberOnlineContext context)
        {
            _context = context;
        }

        public Aluno Aluno { get; set; } = null!;

        public List<Notificacao> Notificacoes { get; set; } = new List<Notificacao>();

        public async Task<IActionResult> OnGetAsync(int alunoId)
        {
            var aluno = await _context.Alunos.FindAsync(alunoId);
            if (aluno == null)
            {
                return NotFound();
            }

            Aluno = aluno;
            Notificacoes = await _context.Notificacoes
                .Where(n => n.AlunoId == alunoId)
                .OrderByDescending(n => n.DataEnvio)
                .ThenByDescending(n => n.Id)
                .ToListAsync();

            return Page();
        }
    }
}
