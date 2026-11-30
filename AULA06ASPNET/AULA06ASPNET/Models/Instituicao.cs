using System.ComponentModel.DataAnnotations;

namespace AULA05ASPNET.Models
{
    public class Instituicao
    {
        [Key]
        public long InstituicaoID { get; set; }

        [Required]
        [StringLength(100)]
        public string? nome { get; set; }

        [Required]
        public string? endereco { get; set; }

        public ICollection<Departamento> Departamentos { get; set; } = new List<Departamento>();
    }
}