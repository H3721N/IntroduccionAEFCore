using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IntroduccionAEFCore.Migrations
{
    /// <inheritdoc />
    public partial class Cambio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PeliculaActores_Actores_ActorId",
                table: "PeliculaActores");

            migrationBuilder.DropForeignKey(
                name: "FK_PeliculaActores_Peliculas_PeliculaId",
                table: "PeliculaActores");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PeliculaActores",
                table: "PeliculaActores");

            migrationBuilder.RenameTable(
                name: "PeliculaActores",
                newName: "PeliculasActores");

            migrationBuilder.RenameIndex(
                name: "IX_PeliculaActores_PeliculaId",
                table: "PeliculasActores",
                newName: "IX_PeliculasActores_PeliculaId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PeliculasActores",
                table: "PeliculasActores",
                columns: new[] { "ActorId", "PeliculaId" });

            migrationBuilder.AddForeignKey(
                name: "FK_PeliculasActores_Actores_ActorId",
                table: "PeliculasActores",
                column: "ActorId",
                principalTable: "Actores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PeliculasActores_Peliculas_PeliculaId",
                table: "PeliculasActores",
                column: "PeliculaId",
                principalTable: "Peliculas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PeliculasActores_Actores_ActorId",
                table: "PeliculasActores");

            migrationBuilder.DropForeignKey(
                name: "FK_PeliculasActores_Peliculas_PeliculaId",
                table: "PeliculasActores");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PeliculasActores",
                table: "PeliculasActores");

            migrationBuilder.RenameTable(
                name: "PeliculasActores",
                newName: "PeliculaActores");

            migrationBuilder.RenameIndex(
                name: "IX_PeliculasActores_PeliculaId",
                table: "PeliculaActores",
                newName: "IX_PeliculaActores_PeliculaId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PeliculaActores",
                table: "PeliculaActores",
                columns: new[] { "ActorId", "PeliculaId" });

            migrationBuilder.AddForeignKey(
                name: "FK_PeliculaActores_Actores_ActorId",
                table: "PeliculaActores",
                column: "ActorId",
                principalTable: "Actores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PeliculaActores_Peliculas_PeliculaId",
                table: "PeliculaActores",
                column: "PeliculaId",
                principalTable: "Peliculas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
