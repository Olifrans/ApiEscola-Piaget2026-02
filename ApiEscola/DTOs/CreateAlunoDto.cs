using System.ComponentModel.DataAnnotations;

namespace ApiEscola.DTOs
{
    public class CreateAlunoDto
    {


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



    }
}
