using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SaberOnline.Data;
using SaberOnline.Models;

namespace SaberOnline.Pages.Alunos
{
    public class EditarModel : PageModel
    {
        private readonly SaberOnlineContext _context;

        public EditarModel(SaberOnlineContext context)
        {
            _context = context;
        }

        public Aluno Aluno { get; set; } = new Aluno();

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

            if (await TryUpdateModelAsync(aluno, "Aluno",
                a => a.Nome, a => a.Email, a => a.Telefone, a => a.DataNascimento))
            {
                await _context.SaveChangesAsync();
                TempData["Mensagem"] = "Aluno alterado com sucesso.";
                return RedirectToPage("Index");
            }

            return Page();
        }
    }
}
