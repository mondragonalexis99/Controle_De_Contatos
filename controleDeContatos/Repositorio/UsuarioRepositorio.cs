using controleDeContatos.Data;
using controleDeContatos.Models;

namespace controleDeContatos.Repositorio {
    public class UsuarioRepositorio : IUsuarioRepositorio {

        private readonly BancoContext _context;

        public UsuarioRepositorio (BancoContext bancoContext) {

           this._context = bancoContext;


        }

        public UsuarioModel BuscarPorLogin(string login) {
            return _context.Usuarios.FirstOrDefault(x => x.Login.ToUpper() == login.ToUpper());
        }


        public bool Apagar(int id) {
             

            UsuarioModel usuarioDB = ListaPorId(id);
            if (usuarioDB == null) throw new System.Exception("Ouve um erro na deleção do usuario!");

            _context.Usuarios.Remove(usuarioDB);
            _context.SaveChanges();
             
            return true;
        
        }

        List<UsuarioModel> IUsuarioRepositorio.BuscarTodos() {
            return _context.Usuarios.ToList();
        }

        public UsuarioModel ListaPorId(int id) {


#pragma warning disable CS8603 // Possível retorno de referência nula.
            return _context.Usuarios.FirstOrDefault(x => x.Id == id);
#pragma warning restore CS8603 // Possível retorno de referência nula.


        }

        public UsuarioModel Adicionar(UsuarioModel usuario) {
            //gravar no banco de dados


            usuario.DataCadastro = DateTime.Now;

            usuario.SetSenhaHash();
            _context.Usuarios.Add(usuario);
            
            
            _context.SaveChanges();

            return usuario;
        }

        public UsuarioModel Atualizar(UsuarioModel usuario ){
            UsuarioModel usuarioDB = ListaPorId(usuario.Id);

            if (usuarioDB == null) throw new System.Exception("Ouve um erro na atulização do contato!");
            usuarioDB.Nome = usuario.Nome;
            usuarioDB.Email = usuario.Email;
            usuarioDB.Login = usuario.Login;
            usuarioDB.Perfil= usuario.Perfil;
            usuarioDB.DataAtualiza = DateTime.Now;  
            

            _context.Usuarios.Update(usuarioDB);
            _context.SaveChanges();
             

            return usuarioDB;
        }

        public UsuarioModel AtualizarUsuarioSemSenha(UsuarioSemSenhaModel usuarioSemSenhaModel) {

            UsuarioModel usuarioDB = ListaPorId(usuarioSemSenhaModel.Id);
            if (usuarioDB == null) throw new System.Exception("Ouve um erro na atulização do contato!");
            usuarioDB.Nome = usuarioSemSenhaModel.Nome;
            usuarioDB.Email = usuarioSemSenhaModel.Email;
            usuarioDB.Login = usuarioSemSenhaModel.Login;
            usuarioDB.Perfil = usuarioSemSenhaModel.Perfil;
            usuarioDB.DataAtualiza = DateTime.Now;


            _context.Usuarios.Update(usuarioDB);
            _context.SaveChanges();


            return usuarioDB;
        }

        public UsuarioModel AlterarSenha(AlterarSenhaModel alterarSenhaModel) {
            UsuarioModel usuarioDB = ListaPorId(alterarSenhaModel.Id);


            if (usuarioDB == null) throw new Exception("Houve um erro na actualização da senha, usuario não encontrado!");

            if (!usuarioDB.SenhaValida(alterarSenhaModel.SenhaAtual)) throw new Exception("Senha atual ñao confere");

            if(usuarioDB.SenhaValida(alterarSenhaModel.NovaSenha)) throw new Exception("Nova Senha debe ser diferente da senha atual!");

           usuarioDB.SetNovaSenha(alterarSenhaModel.NovaSenha);
           usuarioDB.DataAtualiza=DateTime.Now;


            _context.Usuarios.Update(usuarioDB);
            _context.SaveChanges();

            return usuarioDB;
        }

        public UsuarioModel BuscarPorEmailLogin(string login, string email) {
            return _context.Usuarios.FirstOrDefault(x => x.Login.ToUpper() == login.ToUpper() && x.Email == email.ToUpper());
        }

       
    }
}
