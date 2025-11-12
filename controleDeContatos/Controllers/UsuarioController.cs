    using controleDeContatos.Filtres;
using controleDeContatos.Models;
using controleDeContatos.Repositorio;
using Microsoft.AspNetCore.Mvc;

namespace controleDeContatos.Controllers {

    [PaginaRestritaSoamenteAdmin]
    public class UsuarioController : Controller {


        private readonly IUsuarioRepositorio  _usuarioRepositorio;

        public UsuarioController(IUsuarioRepositorio usuarioRepositorio) {
            _usuarioRepositorio = usuarioRepositorio;
        }
        public IActionResult Index() {


            List<UsuarioModel> usuarios = _usuarioRepositorio.BuscarTodos();
            return View(usuarios);

        }

        public IActionResult Criar() {

            return View();

        }

        public IActionResult Editar(int id) {


            UsuarioModel usuario = _usuarioRepositorio.ListaPorId(id);
            
            return View(usuario);

        }

        public IActionResult ApagarConfirma(int id) {
            UsuarioModel usuario = _usuarioRepositorio.ListaPorId(id);
            return View(usuario);

        }

        public IActionResult Apagar(int id) {


            try {

                bool apagado = _usuarioRepositorio.Apagar(id);

                if (apagado) {
                    TempData["MensagemSuceso"] = "Usuario apagado com sucesso";


                }
                else {

                    TempData["MensagemErro"] = "Ops, ñao consiguimos apagar seu usuario!";
                }

                return RedirectToAction("Index");

            }
            catch (Exception erro) {
                TempData["MensagemErro"] = $"Ops, ñao consiguimos apagar seu usuario, tente novamente, mais detalhes do erro : {erro.Message}";
                return RedirectToAction("Index");
            }


        }

        [HttpPost]
        public IActionResult Criar(UsuarioModel usuario) {


            try {
                if (ModelState.IsValid) {
                    _usuarioRepositorio.Adicionar(usuario);
                    TempData["MensagemSuceso"] = "Usuario cadastrado com sucesso";
                    return RedirectToAction("Index");
                }
                return View(usuario);
            }
            catch (Exception erro) {
                TempData["MensagemErro"] = $"Ops, ñao consiguimos cadastrar seu usuario, tente novamente, mais detalhes do erro : {erro.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public IActionResult Alterar(UsuarioSemSenhaModel usuario) {


            try {

                if (ModelState.IsValid) {
                    _usuarioRepositorio.AtualizarUsuarioSemSenha(usuario);
                    TempData["MensagemSuceso"] = "Usuario alterado com sucesso";
                    return RedirectToAction("Index");
                }

                return View("Editar", usuario);
            }
            catch (Exception erro) {

                TempData["MensagemErro"] = $"Ops, ñao consiguimos alterar seu usuario, tente novamente, detalhe do erro : {erro.Message}";
                return RedirectToAction("Index");
            }


        }

    }
}
