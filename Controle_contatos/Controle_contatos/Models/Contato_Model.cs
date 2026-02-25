using System.ComponentModel.DataAnnotations;

namespace Controle_contatos.Models
{
    public class Contato_Model
    {
        // ATRIBUTOS / COLUNAS DA TABELA QUE RECEBE OS DADOS
        public int Id { get; set; }

        [Required(ErrorMessage="Digite o nome do contato")] // usado para deixar os atributos abaixo como obrigatórios
        public string Nome { get; set; }
        [Required(ErrorMessage = "Digite o E-mail do contato")] // usado para deixar os atributos abaixo como obrigatórios
        [EmailAddress(ErrorMessage = "O E-mail digitado não é válido")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Digite o Celular do contato")] // usado para deixar os atributos abaixo como obrigatórios
        [Phone(ErrorMessage = "O Celular digitado não é válido")]
        public string Celular { get; set; }
    }
}
