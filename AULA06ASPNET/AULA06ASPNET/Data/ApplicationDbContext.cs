using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AULA05ASPNET.Models;
using AULA06ASPNET.Models;

namespace AULA06ASPNET.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<AULA05ASPNET.Models.Instituicao> Instituicao { get; set; } = default!;
        public DbSet<AULA05ASPNET.Models.Departamento> Departamento { get; set; } = default!;
        public DbSet<AULA05ASPNET.Models.Curso> Curso { get; set; } = default!;
        public DbSet<AULA05ASPNET.Models.Disciplina> Disciplina { get; set; } = default!;
        public DbSet<AULA05ASPNET.Models.CursoDisciplina> CursoDisciplina { get; set; } = default!;
        public DbSet<AULA06ASPNET.Models.Academico> Academico { get; set; } = default!;
    }
}