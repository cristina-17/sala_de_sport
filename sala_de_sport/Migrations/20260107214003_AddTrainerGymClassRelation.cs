using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace sala_de_sport.Migrations
{
    /// <inheritdoc />
    public partial class AddTrainerGymClassRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DataClasa",
                table: "GymClass",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "StudioID",
                table: "GymClass",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TrainerID",
                table: "GymClass",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_GymClass_StudioID",
                table: "GymClass",
                column: "StudioID");

            migrationBuilder.CreateIndex(
                name: "IX_GymClass_TrainerID",
                table: "GymClass",
                column: "TrainerID");

            migrationBuilder.AddForeignKey(
                name: "FK_GymClass_Studio_StudioID",
                table: "GymClass",
                column: "StudioID",
                principalTable: "Studio",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_GymClass_Trainer_TrainerID",
                table: "GymClass",
                column: "TrainerID",
                principalTable: "Trainer",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GymClass_Studio_StudioID",
                table: "GymClass");

            migrationBuilder.DropForeignKey(
                name: "FK_GymClass_Trainer_TrainerID",
                table: "GymClass");

            migrationBuilder.DropIndex(
                name: "IX_GymClass_StudioID",
                table: "GymClass");

            migrationBuilder.DropIndex(
                name: "IX_GymClass_TrainerID",
                table: "GymClass");

            migrationBuilder.DropColumn(
                name: "DataClasa",
                table: "GymClass");

            migrationBuilder.DropColumn(
                name: "StudioID",
                table: "GymClass");

            migrationBuilder.DropColumn(
                name: "TrainerID",
                table: "GymClass");
        }
    }
}
