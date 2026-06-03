using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinariaApi.Migrations
{
    /// <inheritdoc />
    public partial class CambiosFinales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Animales_Dueños_IdDueno",
                table: "Animales");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Dueños",
                table: "Dueños");

            migrationBuilder.RenameTable(
                name: "Dueños",
                newName: "Duenos");

            migrationBuilder.AddColumn<string>(
                name: "Nombre",
                table: "TiposAnimales",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Descripcion",
                table: "Razas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "RazaIdRaza",
                table: "Animales",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TipoAnimalIdTipoAnimal",
                table: "Animales",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Duenos",
                table: "Duenos",
                column: "IdDueno");

            migrationBuilder.CreateIndex(
                name: "IX_Animales_RazaIdRaza",
                table: "Animales",
                column: "RazaIdRaza");

            migrationBuilder.CreateIndex(
                name: "IX_Animales_TipoAnimalIdTipoAnimal",
                table: "Animales",
                column: "TipoAnimalIdTipoAnimal");

            migrationBuilder.AddForeignKey(
                name: "FK_Animales_Duenos_IdDueno",
                table: "Animales",
                column: "IdDueno",
                principalTable: "Duenos",
                principalColumn: "IdDueno",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Animales_Razas_RazaIdRaza",
                table: "Animales",
                column: "RazaIdRaza",
                principalTable: "Razas",
                principalColumn: "IdRaza");

            migrationBuilder.AddForeignKey(
                name: "FK_Animales_TiposAnimales_TipoAnimalIdTipoAnimal",
                table: "Animales",
                column: "TipoAnimalIdTipoAnimal",
                principalTable: "TiposAnimales",
                principalColumn: "IdTipoAnimal");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Animales_Duenos_IdDueno",
                table: "Animales");

            migrationBuilder.DropForeignKey(
                name: "FK_Animales_Razas_RazaIdRaza",
                table: "Animales");

            migrationBuilder.DropForeignKey(
                name: "FK_Animales_TiposAnimales_TipoAnimalIdTipoAnimal",
                table: "Animales");

            migrationBuilder.DropIndex(
                name: "IX_Animales_RazaIdRaza",
                table: "Animales");

            migrationBuilder.DropIndex(
                name: "IX_Animales_TipoAnimalIdTipoAnimal",
                table: "Animales");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Duenos",
                table: "Duenos");

            migrationBuilder.DropColumn(
                name: "Nombre",
                table: "TiposAnimales");

            migrationBuilder.DropColumn(
                name: "Descripcion",
                table: "Razas");

            migrationBuilder.DropColumn(
                name: "RazaIdRaza",
                table: "Animales");

            migrationBuilder.DropColumn(
                name: "TipoAnimalIdTipoAnimal",
                table: "Animales");

            migrationBuilder.RenameTable(
                name: "Duenos",
                newName: "Dueños");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Dueños",
                table: "Dueños",
                column: "IdDueno");

            migrationBuilder.AddForeignKey(
                name: "FK_Animales_Dueños_IdDueno",
                table: "Animales",
                column: "IdDueno",
                principalTable: "Dueños",
                principalColumn: "IdDueno",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
