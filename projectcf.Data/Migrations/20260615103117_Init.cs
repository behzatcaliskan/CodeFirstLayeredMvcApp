using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace projectcf.Data.Migrations
{
   
    public partial class Init : Migration
    {
     
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departman",
                columns: table => new
                {
                    DepartmanNo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DepartmanAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CalisanSayisi = table.Column<int>(type: "int", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departman", x => x.DepartmanNo);
                });

            migrationBuilder.CreateTable(
                name: "Personels",
                columns: table => new
                {
                    PersonelNo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Yas = table.Column<int>(type: "int", nullable: false),
                    Meslek = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DepartmanNo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personels", x => x.PersonelNo);
                    table.ForeignKey(
                        name: "FK_Personels_Departman_DepartmanNo",
                        column: x => x.DepartmanNo,
                        principalTable: "Departman",
                        principalColumn: "DepartmanNo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Personels_DepartmanNo",
                table: "Personels",
                column: "DepartmanNo");
        }

        
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Personels");

            migrationBuilder.DropTable(
                name: "Departman");
        }
    }
}
