using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace projectcf.Data.Migrations
{
   
    public partial class PersonelAdSoyadEkle : Migration
    {
        
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdSoyad",
                table: "Personels",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }

      
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdSoyad",
                table: "Personels");
        }
    }
}
