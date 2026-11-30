using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AULA06ASPNET.Data.Migrations
{
    /// <inheritdoc />
    public partial class AtualizarBanco : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Curso_Departamento_DepartamentoID",
                table: "Curso");

            migrationBuilder.DropForeignKey(
                name: "FK_CursoDisciplina_Disciplina_DisciplinaID",
                table: "CursoDisciplina");

            migrationBuilder.RenameColumn(
                name: "DepartamentoID",
                table: "Disciplina",
                newName: "DisciplinaID");

            migrationBuilder.AlterColumn<string>(
                name: "nome",
                table: "Disciplina",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "DisciplinaID",
                table: "CursoDisciplina",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<long>(
                name: "DepartamentoID",
                table: "Curso",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Curso_Departamento_DepartamentoID",
                table: "Curso",
                column: "DepartamentoID",
                principalTable: "Departamento",
                principalColumn: "DepartamentoID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CursoDisciplina_Disciplina_DisciplinaID",
                table: "CursoDisciplina",
                column: "DisciplinaID",
                principalTable: "Disciplina",
                principalColumn: "DisciplinaID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Curso_Departamento_DepartamentoID",
                table: "Curso");

            migrationBuilder.DropForeignKey(
                name: "FK_CursoDisciplina_Disciplina_DisciplinaID",
                table: "CursoDisciplina");

            migrationBuilder.RenameColumn(
                name: "DisciplinaID",
                table: "Disciplina",
                newName: "DepartamentoID");

            migrationBuilder.AlterColumn<string>(
                name: "nome",
                table: "Disciplina",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<long>(
                name: "DisciplinaID",
                table: "CursoDisciplina",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "DepartamentoID",
                table: "Curso",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddForeignKey(
                name: "FK_Curso_Departamento_DepartamentoID",
                table: "Curso",
                column: "DepartamentoID",
                principalTable: "Departamento",
                principalColumn: "DepartamentoID");

            migrationBuilder.AddForeignKey(
                name: "FK_CursoDisciplina_Disciplina_DisciplinaID",
                table: "CursoDisciplina",
                column: "DisciplinaID",
                principalTable: "Disciplina",
                principalColumn: "DepartamentoID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
