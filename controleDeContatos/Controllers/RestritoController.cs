using controleDeContatos.Filtres;
using Microsoft.AspNetCore.Mvc;

namespace controleDeContatos.Controllers {

    [PaginaParaUsuarioLogado]
    public class RestritoController : Controller {
        public IActionResult Index() {
            return View();
        }
    }
}
