using controleDeContatos.Data;
using controleDeContatos.Models;

namespace controleDeContatos.Repositorio {
    public class ContatoRepositorio : IContatoRepositorio {

        private readonly BancoContext _context;

        public ContatoRepositorio(BancoContext bancoContext) {

           this._context = bancoContext;
        }


        public ContatoModel ListaPorId(int id) {


    #pragma warning disable CS8603 // Possível retorno de referência nula.
            return _context.Contatos.FirstOrDefault(x => x.Id == id);
    #pragma warning restore CS8603 // Possível retorno de referência nula.
        }
        public List<ContatoModel> BuscarTodos() {
            return _context.Contatos.ToList();
        }
        public ContatoModel Adicionar(ContatoModel contato) {
            //gravar no banco de dados

            _context.Contatos.Add(contato);
            _context.SaveChanges();

                return contato;
        }

        public ContatoModel Atualizar(ContatoModel contato) {
            ContatoModel contatoDB = ListaPorId(contato.Id);

            if (contatoDB == null) throw new System.Exception("Ouve um erro na atulização do contato!");

            contatoDB.Nome = contato.Nome;
            contatoDB.Email = contato.Email;
            contatoDB.Celular = contato.Celular;
            

            _context.Contatos.Update(contatoDB);
            _context.SaveChanges();


            return contatoDB;
            
            
        }

        public bool Apagar(int id) {
             

            ContatoModel contatoDB = ListaPorId(id);
            if (contatoDB == null) throw new System.Exception("Ouve um erro na deleção do contato!");

            _context.Contatos.Remove(contatoDB);
            _context.SaveChanges();
             
            return true;
        
        }
    }
}
