using controleDeContatos.Helper;
using controleDeContatos.Models;
using controleDeContatos.Repositorio;
using Microsoft.AspNetCore.Mvc;

namespace controleDeContatos.Controllers {
    public class LoginController : Controller {




        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly ISessao _sessao;
        private readonly IEmail _email;
        public LoginController(IUsuarioRepositorio usuarioRepositorio, ISessao sessao, IEmail email) {


            _usuarioRepositorio = usuarioRepositorio;
            _sessao = sessao;
            _email=email;   

        }
        public IActionResult Index() {


            // Se usurio estiver logado redireccionar para o home.

            if (_sessao.BuscarSessaoDoUsuario() != null) return RedirectToAction("Index", "Home");
            return View();
        }

        public IActionResult RedefinirSenha() {


            return View();
        }


        public IActionResult Sair() {

            _sessao.RemoverSessaoDoUsuario();

            return RedirectToAction("Index", "Login");

        }



        [HttpPost]
        public IActionResult Entrar(LoginModel loginModel) {
            try {
                if (ModelState.IsValid) {
                    UsuarioModel usuario = _usuarioRepositorio.BuscarPorLogin(loginModel.Login);
                    if (usuario != null) {
                        if (usuario.SenhaValida(loginModel.Senha)) {


                            _sessao.CriarSessaoDoUsuario(usuario);
                            return RedirectToAction("Index", "Home");

                        }


                        TempData["MensagemErro"] = $"A senha do usuário e inválida. Por favor, tente novamente.";
                    }
                    TempData["MensagemErro"] = $"Usuario e/ou senha inválido(s). Por favor, tente novamente.";
                }

                return View("Index");
            }
            catch (Exception erro) {


                TempData["MensagemErro"] = $"Ops, nao conseguimos realizar seu login, tente novamentem, detalhe do erro : {erro.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost] 
        
        
        public IActionResult EnviarLinkParaRedefinirSenha(RedefinirSenhaModel redefinirSenhaModel) {

            try {
                if (ModelState.IsValid) 
                    {
                    UsuarioModel usuario = _usuarioRepositorio.BuscarPorEmailLogin(redefinirSenhaModel.Login, redefinirSenhaModel.Email);
                    if (usuario != null) {

                        string novaSenha = usuario.GerarNovaSenha();
                        
                        string mensagem = $"Caro, Sua nova Senha é   : {novaSenha} ";

                        bool emailEnviado= _email.Enviar(usuario.Email,"Sistema de Contatos - Nova Senha",mensagem);

                       
                        if(emailEnviado) {

                            _usuarioRepositorio.Atualizar(usuario);

                            TempData["MensagemSuceso"] = $"Enviamos para seu e-mail cadastrado una nova senha.";

                        }
                        else {
                         
                            TempData["MensagemErro"] = $"Não conseguimos enviar o email. Por favor, tente novamente";
                        }

                        return  RedirectToAction("Index","Login");
                    }
                    TempData["MensagemErro"] = $"Não conseguimos redefenir sua senha. Por favor, verifique os dados informados";
               }
                return View("RedefinirSenha");
            }
            catch (Exception erro) {

                TempData["MensagemErro"] = $"Ops, nao conseguimos redefinir sua senha, tente novamentem, detalhe do erro : {erro.Message}";
                return RedirectToAction("Index");
            }

        }

    }
}
