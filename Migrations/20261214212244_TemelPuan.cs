using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace betterboxd_web.Migrations
{
    /// <inheritdoc />
    public partial class TemelPuan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "BaseRating",
                table: "Movies",
                type: "numeric(2,1)",
                nullable: false,
                defaultValue: 0m);

            // Var olan filmler: temel puan şimdiki puan olsun. Yorumu olan filmlerde bu,
            // TMDB puanı değil yorum ortalaması olur (eski TMDB puanı saklanmamıştı).
            migrationBuilder.Sql("UPDATE \"Movies\" SET \"BaseRating\" = \"Rating\";");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BaseRating",
                table: "Movies");
        }
    }
}
