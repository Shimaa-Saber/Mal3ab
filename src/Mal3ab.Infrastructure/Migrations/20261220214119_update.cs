using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mal3ab.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class update : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PricingRule_Pitches_PitchId",
                table: "PricingRule");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PricingRule",
                table: "PricingRule");

            migrationBuilder.RenameTable(
                name: "PricingRule",
                newName: "PricingRules");

            migrationBuilder.RenameIndex(
                name: "IX_PricingRule_PitchId",
                table: "PricingRules",
                newName: "IX_PricingRules_PitchId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PricingRules",
                table: "PricingRules",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PricingRules_Pitches_PitchId",
                table: "PricingRules",
                column: "PitchId",
                principalTable: "Pitches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PricingRules_Pitches_PitchId",
                table: "PricingRules");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PricingRules",
                table: "PricingRules");

            migrationBuilder.RenameTable(
                name: "PricingRules",
                newName: "PricingRule");

            migrationBuilder.RenameIndex(
                name: "IX_PricingRules_PitchId",
                table: "PricingRule",
                newName: "IX_PricingRule_PitchId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PricingRule",
                table: "PricingRule",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PricingRule_Pitches_PitchId",
                table: "PricingRule",
                column: "PitchId",
                principalTable: "Pitches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
