using controleDeContatos.Filtres;
using controleDeContatos.Models;
using controleDeContatos.Repositorio;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace controleDeContatos.Controllers {

    [PaginaParaUsuarioLogado]
    public class ContatoController : Controller {


        private readonly IContatoRepositorio _contatoRepositorio;

        public ContatoController(IContatoRepositorio contatoRepositorio) {
            _contatoRepositorio = contatoRepositorio;
        }
        public IActionResult Index() {


            List<ContatoModel> contatos = _contatoRepositorio.BuscarTodos();
            return View(contatos);

        }

        public IActionResult Criar() {

            return View();

        }

        public IActionResult Editar(int id) {


            ContatoModel contato= _contatoRepositorio.ListaPorId(id);
            return View(contato);

        }

        public IActionResult ApagarConfirma(int id ) {
            ContatoModel contato = _contatoRepositorio.ListaPorId(id);
            return View(contato);

        }

        public IActionResult Apagar(int id) {


            try {

                bool apagado = _contatoRepositorio.Apagar(id);

                if (apagado) {
                    TempData["MensagemSuceso"] = "Contato apagado com sucesso";


                }
                else {

                    TempData["MensagemErro"] = "Ops, ñao consiguimos apagar seu contato!";
                }


                
                return RedirectToAction("Index");

            }
            catch (Exception erro) {
                TempData["MensagemErro"] = $"Ops, ñao consiguimos apagar seu contato, tente novamente, mais detalhes do erro : {erro.Message}";
                return RedirectToAction("Index");
            }

            
        }

        [HttpPost]
        public IActionResult Criar(ContatoModel contato) {


            try {
                if (ModelState.IsValid) {
                    _contatoRepositorio.Adicionar(contato);
                    TempData["MensagemSuceso"] = "Contato cadastrado com sucesso";
                    return RedirectToAction("Index");

                }


                return View(contato);

            }
            catch (Exception erro) {
                TempData["MensagemErro"] = $"Ops, ñao consiguimos cadastrar seu contato, tente novamente, mais detalhes do erro : {erro.Message}";
                return RedirectToAction("Index");
            }

        }

        [HttpPost]
        public IActionResult Alterar(ContatoModel contato) {


            try {

                if (ModelState.IsValid) {
                    _contatoRepositorio.Atualizar(contato);
                    TempData["MensagemSuceso"] = "Contato alterado com sucesso";
                    return RedirectToAction("Index");
                }

                return View("Editar", contato);
            }
            catch (Exception erro) {

                TempData["MensagemErro"] = $"Ops, ñao consiguimos alterar seu contato, tente novamente, detalhe do erro : {erro.Message}";
                return RedirectToAction("Index");
            }
            

        }


    }
}
