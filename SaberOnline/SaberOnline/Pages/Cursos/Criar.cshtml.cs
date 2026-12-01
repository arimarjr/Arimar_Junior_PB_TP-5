using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SaberOnline.Data;
using SaberOnline.Models;

namespace SaberOnline.Pages.Cursos
{
    public class CriarModel : PageModel
    {
        private readonly SaberOnlineContext _context;

        public CriarModel(SaberOnlineContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Curso Curso { get; set; } = new Curso();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Cursos.Add(Curso);
            await _context.SaveChangesAsync();
            TempData["Mensagem"] = "Curso cadastrado com sucesso.";
            return RedirectToPage("Index");
        }
    }
}
