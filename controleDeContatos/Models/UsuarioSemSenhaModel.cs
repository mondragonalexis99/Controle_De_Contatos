using controleDeContatos.Enums;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System;

using System.Text;
using controleDeContatos.Helper;
using System.Runtime.InteropServices.Marshalling;


namespace controleDeContatos.Models {
    public class UsuarioSemSenhaModel {

        
        public int Id { get; set; }


        [Required(ErrorMessage ="Digite o nome de usuario")]
        public string? Nome { get; set; }


        [Required(ErrorMessage = "Digite o Login do Usuario")]
        public string? Login { get; set; }


        [Required(ErrorMessage = "Digite o email do Usuario")]
        [EmailAddress(ErrorMessage ="O Emai informado não e valido")]
        public string Email { get; set; }

        public PerfilEnum? Perfil { get; set; }



        

    }
}
