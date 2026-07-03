using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace projectcf.Data.Migrations
{
    
    public partial class AdSoyadEkle : Migration
    {
      
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personels_Departman_DepartmanNo",
                table: "Personels");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Departman",
                table: "Departman");

            migrationBuilder.RenameTable(
                name: "Departman",
                newName: "Departmans");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Departmans",
                table: "Departmans",
                column: "DepartmanNo");

            migrationBuilder.AddForeignKey(
                name: "FK_Personels_Departmans_DepartmanNo",
                table: "Personels",
                column: "DepartmanNo",
                principalTable: "Departmans",
                principalColumn: "DepartmanNo",
                onDelete: ReferentialAction.Cascade);
        }

       
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personels_Departmans_DepartmanNo",
                table: "Personels");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Departmans",
                table: "Departmans");

            migrationBuilder.RenameTable(
                name: "Departmans",
                newName: "Departman");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Departman",
                table: "Departman",
                column: "DepartmanNo");

            migrationBuilder.AddForeignKey(
                name: "FK_Personels_Departman_DepartmanNo",
                table: "Personels",
                column: "DepartmanNo",
                principalTable: "Departman",
                principalColumn: "DepartmanNo",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
