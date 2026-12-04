using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Masarak.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddHybridEnrollment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "hybrid_enrollment_requests",
                columns: table => new
                {
                    RequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    RequestedByUserId = table.Column<int>(type: "int", nullable: false),
                    AcademicYear = table.Column<int>(type: "int", nullable: false),
                    PlanId = table.Column<int>(type: "int", nullable: false),
                    PreferredClassId = table.Column<int>(type: "int", nullable: true),
                    ClassId = table.Column<int>(type: "int", nullable: true),
                    SubscriptionId = table.Column<int>(type: "int", nullable: true),
                    PaymentId = table.Column<int>(type: "int", nullable: true),
                    DecidedByAdminUserId = table.Column<int>(type: "int", nullable: true),
                    SubjectIdsJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    State = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsOpen = table.Column<bool>(type: "bit", nullable: false),
                    ConsumesSeat = table.Column<bool>(type: "bit", nullable: false),
                    ReasonCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DecisionReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HoldUntilUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    StripeSessionId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LastStripeEventId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    StripeCheckoutUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    SuccessUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CancelUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AgreedAmountMinorUnits = table.Column<long>(type: "bigint", nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    PlanDurationDays = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hybrid_enrollment_requests", x => x.RequestId);
                    table.ForeignKey(
                        name: "FK_hybrid_enrollment_requests_classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_hybrid_enrollment_requests_classes_PreferredClassId",
                        column: x => x.PreferredClassId,
                        principalTable: "classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_hybrid_enrollment_requests_payments_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "payments",
                        principalColumn: "PaymentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_hybrid_enrollment_requests_plans_PlanId",
                        column: x => x.PlanId,
                        principalTable: "plans",
                        principalColumn: "PlanId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_hybrid_enrollment_requests_students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_hybrid_enrollment_requests_subscriptions_SubscriptionId",
                        column: x => x.SubscriptionId,
                        principalTable: "subscriptions",
                        principalColumn: "SubscriptionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_hybrid_enrollment_requests_users_DecidedByAdminUserId",
                        column: x => x.DecidedByAdminUserId,
                        principalTable: "users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_hybrid_enrollment_requests_users_RequestedByUserId",
                        column: x => x.RequestedByUserId,
                        principalTable: "users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_hybrid_enrollment_requests_Class_ConsumesSeat_State",
                table: "hybrid_enrollment_requests",
                columns: new[] { "ClassId", "ConsumesSeat", "State" });

            migrationBuilder.CreateIndex(
                name: "IX_hybrid_enrollment_requests_DecidedByAdminUserId",
                table: "hybrid_enrollment_requests",
                column: "DecidedByAdminUserId");

            migrationBuilder.CreateIndex(
                name: "IX_hybrid_enrollment_requests_PaymentId",
                table: "hybrid_enrollment_requests",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_hybrid_enrollment_requests_PlanId",
                table: "hybrid_enrollment_requests",
                column: "PlanId");

            migrationBuilder.CreateIndex(
                name: "IX_hybrid_enrollment_requests_PreferredClassId",
                table: "hybrid_enrollment_requests",
                column: "PreferredClassId");

            migrationBuilder.CreateIndex(
                name: "IX_hybrid_enrollment_requests_RequestedByUserId",
                table: "hybrid_enrollment_requests",
                column: "RequestedByUserId");

            migrationBuilder.CreateIndex(
                name: "UX_hybrid_enrollment_requests_StripeSessionId",
                table: "hybrid_enrollment_requests",
                column: "StripeSessionId",
                unique: true,
                filter: "[StripeSessionId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_hybrid_enrollment_requests_Student_Year_Open",
                table: "hybrid_enrollment_requests",
                columns: new[] { "StudentId", "AcademicYear" },
                unique: true,
                filter: "[IsOpen] = 1");

            migrationBuilder.CreateIndex(
                name: "UX_hybrid_enrollment_requests_SubscriptionId",
                table: "hybrid_enrollment_requests",
                column: "SubscriptionId",
                unique: true,
                filter: "[SubscriptionId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "hybrid_enrollment_requests");
        }
    }
}
