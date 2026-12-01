using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SaberOnline.Data;
using SaberOnline.Models;

namespace SaberOnline.Pages.Cursos
{
    public class EditarModel : PageModel
    {
        private readonly SaberOnlineContext _context;

        public EditarModel(SaberOnlineContext context)
        {
            _context = context;
        }

        public Curso Curso { get; set; } = new Curso();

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

            if (await TryUpdateModelAsync(curso, "Curso",
                c => c.Nome, c => c.Area, c => c.Nivel, c => c.CargaHoraria, c => c.Vagas, c => c.Preco))
            {
                await _context.SaveChangesAsync();
                TempData["Mensagem"] = "Curso alterado com sucesso.";
                return RedirectToPage("Index");
            }

            return Page();
        }
    }
}
