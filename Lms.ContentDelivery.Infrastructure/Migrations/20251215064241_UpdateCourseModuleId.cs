using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lms.ContentDelivery.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCourseModuleId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseModuleContentDelivery_CourseContentDelivery_CourseId",
                table: "CourseModuleContentDelivery");

            migrationBuilder.RenameColumn(
                name: "CourseId",
                table: "CourseModuleContentDelivery",
                newName: "CourseContentDeliveryId");

            migrationBuilder.RenameIndex(
                name: "IX_CourseModuleContentDelivery_CourseId",
                table: "CourseModuleContentDelivery",
                newName: "IX_CourseModuleContentDelivery_CourseContentDeliveryId");

            migrationBuilder.AddColumn<Guid>(
                name: "CourseModuleId",
                table: "CourseModuleContentDelivery",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddForeignKey(
                name: "FK_CourseModuleContentDelivery_CourseContentDelivery_CourseContentDeliveryId",
                table: "CourseModuleContentDelivery",
                column: "CourseContentDeliveryId",
                principalTable: "CourseContentDelivery",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseModuleContentDelivery_CourseContentDelivery_CourseContentDeliveryId",
                table: "CourseModuleContentDelivery");

            migrationBuilder.DropColumn(
                name: "CourseModuleId",
                table: "CourseModuleContentDelivery");

            migrationBuilder.RenameColumn(
                name: "CourseContentDeliveryId",
                table: "CourseModuleContentDelivery",
                newName: "CourseId");

            migrationBuilder.RenameIndex(
                name: "IX_CourseModuleContentDelivery_CourseContentDeliveryId",
                table: "CourseModuleContentDelivery",
                newName: "IX_CourseModuleContentDelivery_CourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseModuleContentDelivery_CourseContentDelivery_CourseId",
                table: "CourseModuleContentDelivery",
                column: "CourseId",
                principalTable: "CourseContentDelivery",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
