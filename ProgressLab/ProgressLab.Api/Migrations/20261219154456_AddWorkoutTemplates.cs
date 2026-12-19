using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProgressLab.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkoutTemplates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WorkoutTemplate",
                columns: table => new
                {
                    WorkoutTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkoutTemplate", x => x.WorkoutTemplateId);
                    table.ForeignKey(
                        name: "FK_WorkoutTemplate_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkoutTemplateExercise",
                columns: table => new
                {
                    WorkoutTemplateExerciseId = table.Column<Guid>(type: "uuid", nullable: false),
                    WorkoutTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExerciseId = table.Column<Guid>(type: "uuid", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkoutTemplateExercise", x => x.WorkoutTemplateExerciseId);
                    table.ForeignKey(
                        name: "FK_WorkoutTemplateExercise_Exercises_ExerciseId",
                        column: x => x.ExerciseId,
                        principalTable: "Exercises",
                        principalColumn: "ExerciseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkoutTemplateExercise_WorkoutTemplate_WorkoutTemplateId",
                        column: x => x.WorkoutTemplateId,
                        principalTable: "WorkoutTemplate",
                        principalColumn: "WorkoutTemplateId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkoutTemplateSet",
                columns: table => new
                {
                    WorkoutTemplateSetId = table.Column<Guid>(type: "uuid", nullable: false),
                    WorkoutTemplateExerciseId = table.Column<Guid>(type: "uuid", nullable: false),
                    SetNumber = table.Column<int>(type: "integer", nullable: false),
                    TargetRepetitions = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkoutTemplateSet", x => x.WorkoutTemplateSetId);
                    table.ForeignKey(
                        name: "FK_WorkoutTemplateSet_WorkoutTemplateExercise_WorkoutTemplateE~",
                        column: x => x.WorkoutTemplateExerciseId,
                        principalTable: "WorkoutTemplateExercise",
                        principalColumn: "WorkoutTemplateExerciseId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WorkoutTemplate_UserId",
                table: "WorkoutTemplate",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkoutTemplateExercise_ExerciseId",
                table: "WorkoutTemplateExercise",
                column: "ExerciseId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkoutTemplateExercise_WorkoutTemplateId_Order",
                table: "WorkoutTemplateExercise",
                columns: new[] { "WorkoutTemplateId", "Order" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkoutTemplateSet_WorkoutTemplateExerciseId_SetNumber",
                table: "WorkoutTemplateSet",
                columns: new[] { "WorkoutTemplateExerciseId", "SetNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WorkoutTemplateSet");

            migrationBuilder.DropTable(
                name: "WorkoutTemplateExercise");

            migrationBuilder.DropTable(
                name: "WorkoutTemplate");
        }
    }
}
