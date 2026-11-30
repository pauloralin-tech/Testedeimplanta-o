using System.ComponentModel.DataAnnotations;

namespace AULA05ASPNET.Models
{
    public class Departamento
    {
        [Key]
        public long DepartamentoID { get; set; }

        [Required]
        public string? nome { get; set; }

        [Required]
        public long InstituicaoID { get; set; }

        public Instituicao? instituicao { get; set; }
    }
}