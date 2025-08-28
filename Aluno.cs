using System.ComponentModel.DataAnnotations;

namespace EscolaSimples.Models
{
    public class Aluno
    {
        [Required(ErrorMessage = "O nome é obrigatório")]
        [Display(Name = "Nome do Aluno")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "A matrícula é obrigatória")]
        [Display(Name = "Número da Matrícula")]
        public string Matricula { get; set; }

        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; }

        [Display(Name = "Idade")]
        [Range(16, 100, ErrorMessage = "A idade deve estar entre 16 e 80 anos")]
        public int? Idade { get; set; }
    }
}