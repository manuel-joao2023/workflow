using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WorkflowServiceApi.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Workflow",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    WorkflowTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: true),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastUpdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Workflow", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WorkflowSequence",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IdWorkflowTypeStepCurrent = table.Column<Guid>(type: "uuid", nullable: false),
                    IdWorkflowTypeStepNext = table.Column<Guid>(type: "uuid", nullable: true),
                    WorkflowTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastUpdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowSequence", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WorkflowType",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastUpdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WorkflowTypeStep",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    WorkflowTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastUpdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowTypeStep", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowTypeStep_WorkflowType_WorkflowTypeId",
                        column: x => x.WorkflowTypeId,
                        principalTable: "WorkflowType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkflowExecution",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IdWorkflowTypeStepCurrent = table.Column<Guid>(type: "uuid", nullable: false),
                    IdWorflow = table.Column<Guid>(type: "uuid", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    ParametersCriator = table.Column<string>(type: "text", nullable: true),
                    ParametersExecution = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ExecutionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ExpirationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsLock = table.Column<bool>(type: "boolean", nullable: false),
                    WorkflowTypeStepNextId = table.Column<Guid>(type: "uuid", nullable: true),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastUpdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowExecution", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowExecution_WorkflowTypeStep_IdWorkflowTypeStepCurrent",
                        column: x => x.IdWorkflowTypeStepCurrent,
                        principalTable: "WorkflowTypeStep",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WorkflowExecution_WorkflowTypeStep_WorkflowTypeStepNextId",
                        column: x => x.WorkflowTypeStepNextId,
                        principalTable: "WorkflowTypeStep",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "WorkflowHistory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IdWorkflowTypeStepCurrent = table.Column<Guid>(type: "uuid", nullable: false),
                    IdWorkflowTypeStepNext = table.Column<Guid>(type: "uuid", nullable: false),
                    IdWorflow = table.Column<Guid>(type: "uuid", nullable: false),
                    ParametersCriator = table.Column<string>(type: "text", nullable: true),
                    ParametersExecution = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ExecutionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ExpirationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastUpdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowHistory_WorkflowTypeStep_IdWorkflowTypeStepCurrent",
                        column: x => x.IdWorkflowTypeStepCurrent,
                        principalTable: "WorkflowTypeStep",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WorkflowHistory_WorkflowTypeStep_IdWorkflowTypeStepNext",
                        column: x => x.IdWorkflowTypeStepNext,
                        principalTable: "WorkflowTypeStep",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Workflow",
                columns: new[] { "Id", "Active", "DateCreated", "ExpirationDate", "LastUpdate", "Status", "WorkflowTypeId" },
                values: new object[] { new Guid("df01eaed-2d2a-40d5-b8c7-ef7975ac10d4"), true, new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(1986), null, new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(1987), 1, new Guid("0e1946c3-6b89-4e7e-a9de-22f921ed4074") });

            migrationBuilder.InsertData(
                table: "WorkflowSequence",
                columns: new[] { "Id", "Active", "DateCreated", "IdWorkflowTypeStepCurrent", "IdWorkflowTypeStepNext", "LastUpdate", "Order", "WorkflowTypeId" },
                values: new object[,]
                {
                    { new Guid("19789811-6de1-4a71-b72d-ce7958710f93"), true, new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2066), new Guid("a37a147f-8f9a-48c6-be47-e599fc2b8a22"), new Guid("937f1ac2-2fae-4455-a415-4b3ceb38173b"), new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2066), 5, new Guid("0e1946c3-6b89-4e7e-a9de-22f921ed4074") },
                    { new Guid("4ecd7662-9acb-41c0-8e62-2e890b449598"), true, new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2058), new Guid("123da0bd-a3a8-4302-9d7f-e78175ced464"), new Guid("71adc218-4a04-4359-96fa-503a090cdc8f"), new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2058), 3, new Guid("0e1946c3-6b89-4e7e-a9de-22f921ed4074") },
                    { new Guid("758c2d68-f466-46bc-af35-ba300b6e9272"), true, new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2062), new Guid("71adc218-4a04-4359-96fa-503a090cdc8f"), new Guid("a37a147f-8f9a-48c6-be47-e599fc2b8a22"), new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2062), 4, new Guid("0e1946c3-6b89-4e7e-a9de-22f921ed4074") },
                    { new Guid("b72daff1-33f9-4ffc-af8e-2c9e7112cb38"), true, new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2054), new Guid("eddd16cf-585f-452e-b1aa-3ed91be761a8"), new Guid("123da0bd-a3a8-4302-9d7f-e78175ced464"), new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2054), 2, new Guid("0e1946c3-6b89-4e7e-a9de-22f921ed4074") },
                    { new Guid("f80e8e4f-2f90-44ac-a877-5b349b61be9c"), true, new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2047), new Guid("4bbb1241-b65b-411c-ba65-52901ccee7da"), new Guid("eddd16cf-585f-452e-b1aa-3ed91be761a8"), new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2048), 1, new Guid("0e1946c3-6b89-4e7e-a9de-22f921ed4074") }
                });

            migrationBuilder.InsertData(
                table: "WorkflowType",
                columns: new[] { "Id", "Active", "DateCreated", "Description", "LastUpdate", "Name" },
                values: new object[] { new Guid("0e1946c3-6b89-4e7e-a9de-22f921ed4074"), true, new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(1835), "Siispa Workflow", new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(1838), "Siispa" });

            migrationBuilder.InsertData(
                table: "WorkflowTypeStep",
                columns: new[] { "Id", "Active", "DateCreated", "Description", "LastUpdate", "WorkflowTypeId" },
                values: new object[,]
                {
                    { new Guid("123da0bd-a3a8-4302-9d7f-e78175ced464"), true, new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2014), "Penal", new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2015), new Guid("0e1946c3-6b89-4e7e-a9de-22f921ed4074") },
                    { new Guid("4bbb1241-b65b-411c-ba65-52901ccee7da"), true, new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2007), "Registo", new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2008), new Guid("0e1946c3-6b89-4e7e-a9de-22f921ed4074") },
                    { new Guid("71adc218-4a04-4359-96fa-503a090cdc8f"), true, new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2021), "Prisional", new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2021), new Guid("0e1946c3-6b89-4e7e-a9de-22f921ed4074") },
                    { new Guid("937f1ac2-2fae-4455-a415-4b3ceb38173b"), true, new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2026), "Arquivo", new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2027), new Guid("0e1946c3-6b89-4e7e-a9de-22f921ed4074") },
                    { new Guid("a37a147f-8f9a-48c6-be47-e599fc2b8a22"), true, new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2023), "Confirmacao Encarceramento", new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2024), new Guid("0e1946c3-6b89-4e7e-a9de-22f921ed4074") },
                    { new Guid("eddd16cf-585f-452e-b1aa-3ed91be761a8"), true, new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2011), "Digitalizacao", new DateTime(2024, 5, 22, 13, 7, 34, 941, DateTimeKind.Utc).AddTicks(2011), new Guid("0e1946c3-6b89-4e7e-a9de-22f921ed4074") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowExecution_IdWorkflowTypeStepCurrent",
                table: "WorkflowExecution",
                column: "IdWorkflowTypeStepCurrent");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowExecution_WorkflowTypeStepNextId",
                table: "WorkflowExecution",
                column: "WorkflowTypeStepNextId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowHistory_IdWorkflowTypeStepCurrent",
                table: "WorkflowHistory",
                column: "IdWorkflowTypeStepCurrent");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowHistory_IdWorkflowTypeStepNext",
                table: "WorkflowHistory",
                column: "IdWorkflowTypeStepNext");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTypeStep_WorkflowTypeId",
                table: "WorkflowTypeStep",
                column: "WorkflowTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Workflow");

            migrationBuilder.DropTable(
                name: "WorkflowExecution");

            migrationBuilder.DropTable(
                name: "WorkflowHistory");

            migrationBuilder.DropTable(
                name: "WorkflowSequence");

            migrationBuilder.DropTable(
                name: "WorkflowTypeStep");

            migrationBuilder.DropTable(
                name: "WorkflowType");
        }
    }
}
