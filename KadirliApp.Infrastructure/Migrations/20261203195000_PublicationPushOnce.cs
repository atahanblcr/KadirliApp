using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KadirliApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PublicationPushOnce : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_push_campaigns_publication_source_id_unique",
                table: "push_campaigns",
                columns: new[] { "source", "source_id" },
                unique: true,
                filter: "source IN ('campaign', 'death', 'event') AND source_id IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_push_campaigns_publication_source_id_unique",
                table: "push_campaigns");
        }
    }
}
