using controleDeContatos.Helper;
using controleDeContatos.Models;
using controleDeContatos.Repositorio;
using Microsoft.AspNetCore.Mvc;

namespace controleDeContatos.Controllers {
    public class AlterarSenhaController : Controller {


        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly ISessao _sessao;

        public AlterarSenhaController(IUsuarioRepositorio usuarioRepositorio, ISessao sessao) {


            _usuarioRepositorio= usuarioRepositorio;
            _sessao = sessao;
        }
        public IActionResult Index() {
            return View();
        }


        [HttpPost]
        public IActionResult Alterar(AlterarSenhaModel alterarSenhaModel) {

            try {
                UsuarioModel usuarioLogado =_sessao.BuscarSessaoDoUsuario();
                alterarSenhaModel.Id=usuarioLogado.Id;


                if (ModelState.IsValid) {

                    _usuarioRepositorio.AlterarSenha(alterarSenhaModel);

                    TempData["MensagemSuceso"] = "Senha alterada com succeso";
                    return View("Index", alterarSenhaModel);

                }

                return View("Index",alterarSenhaModel);

            }
            catch (Exception erro) {


                TempData["MensagemErro"] = $"Ops, não conseguimos alterar sua senha, tente novamente, detalhe do erro:{erro.Message}";

                return View("Index", alterarSenhaModel);
            }

        }
    }

}
