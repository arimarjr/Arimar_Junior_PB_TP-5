using Microsoft.AspNetCore.Mvc.RazorPages;
using SaberOnline.Services;

namespace SaberOnline.Pages.Relatorio
{
    public class IndexModel : PageModel
    {
        private readonly MatriculaService _service;

        public IndexModel(MatriculaService service)
        {
            _service = service;
        }

        public List<ItemRelatorio> Itens { get; set; } = new List<ItemRelatorio>();

        public async Task OnGetAsync()
        {
            Itens = await _service.GerarRelatorioAsync();
        }
    }
}
