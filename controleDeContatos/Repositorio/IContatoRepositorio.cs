using controleDeContatos.Models;

namespace controleDeContatos.Repositorio {
    public interface IContatoRepositorio {



        //listar todo
        List<ContatoModel> BuscarTodos();

        //Listar por ID
        ContatoModel ListaPorId(int id);

        //Criar
        ContatoModel Adicionar (ContatoModel contato);

        //atualizar

        ContatoModel Atualizar(ContatoModel contato);

        //Apagar
        bool Apagar(int id);
        

    }
}
