using System.Net;
using System.Net.Mail;

namespace controleDeContatos.Helper {
    public class Email : IEmail {

        private readonly IConfiguration _configuration;

        public Email(IConfiguration configuration) {
            _configuration = configuration; 
        }
        public bool Enviar(string email, string assunto, string mensagem) {
            try {
                string host = _configuration.GetValue<string>("SMTP:Host");
                string nome = _configuration.GetValue<string>("SMTP:Nome");
                string username = _configuration.GetValue<string>("SMTP:UserName");
                string senha = _configuration.GetValue<string>("SMTP:Senha");
                int porta = _configuration.GetValue<int>("SMTP:Porta");


                MailMessage maill = new MailMessage() {


                From = new MailAddress(username,nome)
                };
                maill.To.Add(email);
                maill.Subject = assunto;
                maill.Body = mensagem;
                maill.IsBodyHtml = true;
                maill.Priority = MailPriority.High;



                using (SmtpClient smtp =new SmtpClient(host,porta)) {

                    smtp.Credentials = new NetworkCredential(username, senha);
                    smtp.EnableSsl= true;   
                    smtp.Send(maill);

                    return true;
                }
                
            }
            catch (Exception ) {
                // gravar log de erro ao enviar e-mail.
                return false;
            }
        }
    }
}
