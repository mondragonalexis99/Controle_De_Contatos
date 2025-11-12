using controleDeContatos.Models;

namespace controleDeContatos.Repositorio {
    public interface IUsuarioRepositorio {




        UsuarioModel BuscarPorEmailLogin(string login, string email);
        
        
        UsuarioModel BuscarPorLogin(String login);




        //listar todo
        List<UsuarioModel> BuscarTodos();

        //Listar por ID
        UsuarioModel ListaPorId(int id);

        //Criar
        UsuarioModel Adicionar (UsuarioModel usuario);

        //atualizar

        UsuarioModel Atualizar(UsuarioModel usuario);

        UsuarioModel AtualizarUsuarioSemSenha(UsuarioSemSenhaModel usuarioSemSenhaModel);


        //alterar senha

        UsuarioModel AlterarSenha(AlterarSenhaModel alterarSenhaModel);

        //Apagar
        bool Apagar(int id);
        

    }
}
