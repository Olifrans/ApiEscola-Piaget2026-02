using System.ComponentModel.DataAnnotations;

namespace ApiEscola.Models
{
    public class Aluno
    {

        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string? Nome { get; set; }

        [EmailAddress]
        [Required]
        [StringLength(150)]
        public string? Email { get; set; }

        [Phone]
        [StringLength(20)]
        public string? Telefone { get; set; }


        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }

    }
}
