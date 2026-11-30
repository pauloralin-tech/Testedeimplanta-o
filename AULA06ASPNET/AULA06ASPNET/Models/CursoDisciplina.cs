using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AULA05ASPNET.Models
{
    public class CursoDisciplina
    {
        [Key]
        [Required]
        public long? cursoID { get; set; }

        [ForeignKey("cursoID")]
        public Curso Curso { get; set; }

        public long? DisciplinaID { get; set; }

        public Disciplina Disciplina { get; set; }
    }
}
