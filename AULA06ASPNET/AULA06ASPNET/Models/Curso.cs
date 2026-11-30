using System.ComponentModel.DataAnnotations;

namespace AULA05ASPNET.Models
{
    public class Curso
    {
        [Key]
        public long cursoID { get; set; }

        [Required]
        public string? nome { get; set; }

        public long DepartamentoID { get; set; }

        public Departamento? departamento { get; set; }

        public virtual ICollection<CursoDisciplina> CursosDisciplinas { get; set; }
            = new List<CursoDisciplina>();
    }
}