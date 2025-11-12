using controleDeContatos.Models;

namespace controleDeContatos.Helper {
    public interface ISessao {


        void CriarSessaoDoUsuario(UsuarioModel usuario);
        void RemoverSessaoDoUsuario();

        UsuarioModel BuscarSessaoDoUsuario();
    }
}
