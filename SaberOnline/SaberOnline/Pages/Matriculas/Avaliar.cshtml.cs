using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SaberOnline.Services;

namespace SaberOnline.Pages.Matriculas
{
    public class AvaliarModel : PageModel
    {
        private readonly MatriculaService _service;

        public AvaliarModel(MatriculaService service)
        {
            _service = service;
        }

        [BindProperty]
        public int Nota { get; set; } = 5;

        [BindProperty]
        public string? Comentario { get; set; }

        public SelectList Notas { get; set; } = new SelectList(new[] { 1, 2, 3, 4, 5 });

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var resultado = await _service.AvaliarCursoAsync(id, Nota, Comentario);

            if (resultado.Sucesso)
            {
                TempData["Mensagem"] = resultado.Mensagem;
            }
            else
            {
                TempData["Erro"] = resultado.Mensagem;
            }

            return RedirectToPage("Detalhes", new { id });
        }
    }
}
