using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinariaApi.Migrations
{
    /// <inheritdoc />
    public partial class InicialFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdRaza",
                table: "Animales",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Tratamientos_IdAnimal",
                table: "Tratamientos",
                column: "IdAnimal");

            migrationBuilder.CreateIndex(
                name: "IX_Tratamientos_IdMedicamento",
                table: "Tratamientos",
                column: "IdMedicamento");

            migrationBuilder.CreateIndex(
                name: "IX_Razas_IdTipoAnimal",
                table: "Razas",
                column: "IdTipoAnimal");

            migrationBuilder.CreateIndex(
                name: "IX_Atenciones_IdAnimal",
                table: "Atenciones",
                column: "IdAnimal");

            migrationBuilder.CreateIndex(
                name: "IX_Atenciones_IdMedicamento",
                table: "Atenciones",
                column: "IdMedicamento");

            migrationBuilder.CreateIndex(
                name: "IX_Animales_IdDueno",
                table: "Animales",
                column: "IdDueno");

            migrationBuilder.CreateIndex(
                name: "IX_Animales_IdRaza",
                table: "Animales",
                column: "IdRaza");

            migrationBuilder.CreateIndex(
                name: "IX_Animales_IdTipoAnimal",
                table: "Animales",
                column: "IdTipoAnimal");

            migrationBuilder.AddForeignKey(
                name: "FK_Animales_Dueños_IdDueno",
                table: "Animales",
                column: "IdDueno",
                principalTable: "Dueños",
                principalColumn: "IdDueno",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Animales_Razas_IdRaza",
                table: "Animales",
                column: "IdRaza",
                principalTable: "Razas",
                principalColumn: "IdRaza");

            migrationBuilder.AddForeignKey(
                name: "FK_Animales_TiposAnimales_IdTipoAnimal",
                table: "Animales",
                column: "IdTipoAnimal",
                principalTable: "TiposAnimales",
                principalColumn: "IdTipoAnimal");

            migrationBuilder.AddForeignKey(
                name: "FK_Atenciones_Animales_IdAnimal",
                table: "Atenciones",
                column: "IdAnimal",
                principalTable: "Animales",
                principalColumn: "IdAnimal",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Atenciones_Medicamentos_IdMedicamento",
                table: "Atenciones",
                column: "IdMedicamento",
                principalTable: "Medicamentos",
                principalColumn: "IdMedicamento",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Razas_TiposAnimales_IdTipoAnimal",
                table: "Razas",
                column: "IdTipoAnimal",
                principalTable: "TiposAnimales",
                principalColumn: "IdTipoAnimal");

            migrationBuilder.AddForeignKey(
                name: "FK_Tratamientos_Animales_IdAnimal",
                table: "Tratamientos",
                column: "IdAnimal",
                principalTable: "Animales",
                principalColumn: "IdAnimal",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tratamientos_Medicamentos_IdMedicamento",
                table: "Tratamientos",
                column: "IdMedicamento",
                principalTable: "Medicamentos",
                principalColumn: "IdMedicamento",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Animales_Dueños_IdDueno",
                table: "Animales");

            migrationBuilder.DropForeignKey(
                name: "FK_Animales_Razas_IdRaza",
                table: "Animales");

            migrationBuilder.DropForeignKey(
                name: "FK_Animales_TiposAnimales_IdTipoAnimal",
                table: "Animales");

            migrationBuilder.DropForeignKey(
                name: "FK_Atenciones_Animales_IdAnimal",
                table: "Atenciones");

            migrationBuilder.DropForeignKey(
                name: "FK_Atenciones_Medicamentos_IdMedicamento",
                table: "Atenciones");

            migrationBuilder.DropForeignKey(
                name: "FK_Razas_TiposAnimales_IdTipoAnimal",
                table: "Razas");

            migrationBuilder.DropForeignKey(
                name: "FK_Tratamientos_Animales_IdAnimal",
                table: "Tratamientos");

            migrationBuilder.DropForeignKey(
                name: "FK_Tratamientos_Medicamentos_IdMedicamento",
                table: "Tratamientos");

            migrationBuilder.DropIndex(
                name: "IX_Tratamientos_IdAnimal",
                table: "Tratamientos");

            migrationBuilder.DropIndex(
                name: "IX_Tratamientos_IdMedicamento",
                table: "Tratamientos");

            migrationBuilder.DropIndex(
                name: "IX_Razas_IdTipoAnimal",
                table: "Razas");

            migrationBuilder.DropIndex(
                name: "IX_Atenciones_IdAnimal",
                table: "Atenciones");

            migrationBuilder.DropIndex(
                name: "IX_Atenciones_IdMedicamento",
                table: "Atenciones");

            migrationBuilder.DropIndex(
                name: "IX_Animales_IdDueno",
                table: "Animales");

            migrationBuilder.DropIndex(
                name: "IX_Animales_IdRaza",
                table: "Animales");

            migrationBuilder.DropIndex(
                name: "IX_Animales_IdTipoAnimal",
                table: "Animales");

            migrationBuilder.DropColumn(
                name: "IdRaza",
                table: "Animales");
        }
    }
}
