using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TSP_LAB1.Migrations
{
    /// <inheritdoc />
    public partial class ChangeCategorySortOrderToInt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "Categories"
                ALTER COLUMN "SortOrder" TYPE integer
                USING "SortOrder"::integer;
                """);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Category_SortOrder",
                table: "Categories",
                sql: "\"SortOrder\" BETWEEN 0 AND 9999");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Category_SortOrder",
                table: "Categories");

            migrationBuilder.Sql("""
                ALTER TABLE "Categories"
                ALTER COLUMN "SortOrder" TYPE text
                USING "SortOrder"::text;
                """);
        }
    }
}