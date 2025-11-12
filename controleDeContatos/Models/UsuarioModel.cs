using controleDeContatos.Enums;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System;

using System.Text;
using controleDeContatos.Helper;
using System.Runtime.InteropServices.Marshalling;


namespace controleDeContatos.Models {
    public class UsuarioModel {

        
        public int Id { get; set; }


        [Required(ErrorMessage ="Digite o nome de usuario")]
        public string? Nome { get; set; }


        [Required(ErrorMessage = "Digite o Login do Usuario")]
        public string? Login { get; set; }


        [Required(ErrorMessage = "Digite o email do Usuario")]
        [EmailAddress(ErrorMessage ="O Emai informado não e valido")]
        public string? Email { get; set; }

        public PerfilEnum? Perfil { get; set; }



        [Required(ErrorMessage = "Digite a senha do usuario")]
        public string? Senha { get; set; }

        public DateTime? DataCadastro { get; set; }

        public DateTime? DataAtualiza{ get; set; }

        public virtual List<ContatoModel>? Contatos { get; set; }


        public bool SenhaValida(string senha) {



            return Senha == senha.GerarHash();
        }

        //agregado para cripto a senha

        public void SetSenhaHash() {


            Senha = Senha.GerarHash();
        }


        public void SetNovaSenha(string novaSenha) {


            Senha = novaSenha.GerarHash();
        }


        public string GerarNovaSenha() {

            string novaSenha= Guid.NewGuid().ToString().Substring(0,8);

            Senha = novaSenha.GerarHash();
            return novaSenha;
        }
    

    }
}
