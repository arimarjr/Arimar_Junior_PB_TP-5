using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SaberOnline.Data;
using SaberOnline.Services;

namespace SaberOnline.Pages.ListaEspera
{
    public class IndexModel : PageModel
    {
        private readonly SaberOnlineContext _context;
        private readonly MatriculaService _service;

        public IndexModel(SaberOnlineContext context, MatriculaService service)
        {
            _context = context;
            _service = service;
        }

        public List<IGrouping<string, Models.ListaEspera>> Grupos { get; set; } = new List<IGrouping<string, Models.ListaEspera>>();

        public async Task OnGetAsync()
        {
            var itens = await _context.ListasEspera
                .Include(l => l.Aluno)
                .Include(l => l.Curso)
                .OrderBy(l => l.CursoId)
                .ThenBy(l => l.Posicao)
                .ToListAsync();

            Grupos = itens.GroupBy(l => l.Curso != null ? l.Curso.Nome : string.Empty).ToList();
        }

        public async Task<IActionResult> OnPostRemoverAsync(int id)
        {
            var resultado = await _service.SairDaListaEsperaAsync(id);

            if (resultado.Sucesso)
            {
                TempData["Mensagem"] = resultado.Mensagem;
            }
            else
            {
                TempData["Erro"] = resultado.Mensagem;
            }

            return RedirectToPage();
        }
    }
}
