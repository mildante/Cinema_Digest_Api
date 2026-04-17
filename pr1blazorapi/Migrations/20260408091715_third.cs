using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace pr1blazorapi.Migrations
{
    /// <inheritdoc />
    public partial class third : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MovieMessages",
                columns: table => new
                {
                    id_message = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    text = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_edited = table.Column<bool>(type: "boolean", nullable: false),
                    id_user = table.Column<int>(type: "integer", nullable: false),
                    id_movie = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovieMessages", x => x.id_message);
                    table.ForeignKey(
                        name: "FK_MovieMessages_Movies_id_movie",
                        column: x => x.id_movie,
                        principalTable: "Movies",
                        principalColumn: "id_movie",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MovieMessages_Users_id_user",
                        column: x => x.id_user,
                        principalTable: "Users",
                        principalColumn: "id_user",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PrivateMessages",
                columns: table => new
                {
                    id_message = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    text = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_edited = table.Column<bool>(type: "boolean", nullable: false),
                    id_user = table.Column<int>(type: "integer", nullable: false),
                    id_receiver = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrivateMessages", x => x.id_message);
                    table.ForeignKey(
                        name: "FK_PrivateMessages_Users_id_receiver",
                        column: x => x.id_receiver,
                        principalTable: "Users",
                        principalColumn: "id_user",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PrivateMessages_Users_id_user",
                        column: x => x.id_user,
                        principalTable: "Users",
                        principalColumn: "id_user",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MovieMessages_id_movie",
                table: "MovieMessages",
                column: "id_movie");

            migrationBuilder.CreateIndex(
                name: "IX_MovieMessages_id_user",
                table: "MovieMessages",
                column: "id_user");

            migrationBuilder.CreateIndex(
                name: "IX_PrivateMessages_id_receiver",
                table: "PrivateMessages",
                column: "id_receiver");

            migrationBuilder.CreateIndex(
                name: "IX_PrivateMessages_id_user",
                table: "PrivateMessages",
                column: "id_user");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MovieMessages");

            migrationBuilder.DropTable(
                name: "PrivateMessages");
        }
    }
}
