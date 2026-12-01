using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SaberOnline.Data;
using SaberOnline.Models;

namespace SaberOnline.Pages.Alunos
{
    public class CriarModel : PageModel
    {
        private readonly SaberOnlineContext _context;

        public CriarModel(SaberOnlineContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Aluno Aluno { get; set; } = new Aluno();

        public void OnGet()
        {
            Aluno.DataNascimento = new DateTime(2000, 1, 1);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Alunos.Add(Aluno);
            await _context.SaveChangesAsync();
            TempData["Mensagem"] = "Aluno cadastrado com sucesso.";
            return RedirectToPage("Index");
        }
    }
}
