using System.ComponentModel.DataAnnotations;

namespace AULA05ASPNET.Models
{
    public class Disciplina
    {
        [Key]
        public long DisciplinaID { get; set; }

        [Required]
        [StringLength(100)]
        public string? nome { get; set; }

        public virtual ICollection<CursoDisciplina> CursoDisciplinas { get; set; }
            = new List<CursoDisciplina>();
    }
}