using System.ComponentModel.DataAnnotations;

namespace controleDeContatos.Models {
    public class ContatoModel {

        public int Id { get; set; }

        [Required(ErrorMessage = "Digite o nome do contato")]
        [StringLength(60, MinimumLength = 3, ErrorMessage = "{0} size shold be between {2} and {1}")]
        public string Nome { get; set; }
            
        [Required(ErrorMessage = "Digite o e-mail do contato")]
        [EmailAddress(ErrorMessage = "O e-mail informado não é valido!")]
        public string Email { get; set; }


        [Required(ErrorMessage = "Digite o celular do contato")]
        
        public string Celular { get; set;}


        public UsuarioModel? Usuario { get; set; }

        public int? UsuarioId { get; set; }



     
    }
}
