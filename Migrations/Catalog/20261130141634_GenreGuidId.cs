using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspCoreFirstApp.Migrations.Catalog
{
    /// <summary>
    /// Genre.Id and Movie.GenreId: int identity -> Guid.
    /// SQL Server cannot alter an identity int column into a uniqueidentifier, so the
    /// migration adds Guid columns, copies the data (genre name decides the Guid for the
    /// seeded genres, any other genre gets NEWID()), then swaps the columns.
    /// </summary>
    public partial class GenreGuidId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Movies_Genres_GenreId",
                table: "Movies");

            migrationBuilder.DropIndex(
                name: "IX_Movies_GenreId",
                table: "Movies");

            migrationBuilder.AddColumn<Guid>(
                name: "GenreGuid",
                table: "Genres",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GenreGuid",
                table: "Movies",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.Sql(@"
UPDATE Genres SET GenreGuid = CASE Name
    WHEN N'Action'          THEN '84ca0bcd-082c-49cb-aa77-ea2f1f5f8285'
    WHEN N'Drame'           THEN '79e6f638-d7e7-4f63-8365-f172cb925381'
    WHEN N'Science-fiction' THEN '3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c'
    WHEN N'Comédie'         THEN 'b7d1e5a2-6c34-4f08-9a1b-2c8e7d4f0a93'
    ELSE NEWID() END");

            migrationBuilder.Sql(@"
UPDATE m SET m.GenreGuid = g.GenreGuid
FROM Movies m INNER JOIN Genres g ON g.Id = m.GenreId");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Genres",
                table: "Genres");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Genres");

            migrationBuilder.RenameColumn(
                name: "GenreGuid",
                table: "Genres",
                newName: "Id");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "Genres",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Genres",
                table: "Genres",
                column: "Id");

            migrationBuilder.DropColumn(
                name: "GenreId",
                table: "Movies");

            migrationBuilder.RenameColumn(
                name: "GenreGuid",
                table: "Movies",
                newName: "GenreId");

            migrationBuilder.AlterColumn<Guid>(
                name: "GenreId",
                table: "Movies",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Movies_GenreId",
                table: "Movies",
                column: "GenreId");

            migrationBuilder.AddForeignKey(
                name: "FK_Movies_Genres_GenreId",
                table: "Movies",
                column: "GenreId",
                principalTable: "Genres",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // The original int identifiers cannot be rebuilt from Guids.
            // Restore the backup taken before this migration instead.
            throw new NotSupportedException("GenreGuidId cannot be reverted. Restore the CinemaDb backup.");
        }
    }
}
