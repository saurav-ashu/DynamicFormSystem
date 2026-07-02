using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DynamicFormSystem.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FormDefinitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FormKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    SectionTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormDefinitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FormFields",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FormDefinitionId = table.Column<int>(type: "int", nullable: false),
                    FieldKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Label = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    InputType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DefaultValue = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Placeholder = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ColumnSpan = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    OptionsSource = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormFields", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormFields_FormDefinitions_FormDefinitionId",
                        column: x => x.FormDefinitionId,
                        principalTable: "FormDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FormSubmissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FormDefinitionId = table.Column<int>(type: "int", nullable: false),
                    SubmittedByUserId = table.Column<int>(type: "int", nullable: true),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormSubmissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormSubmissions_FormDefinitions_FormDefinitionId",
                        column: x => x.FormDefinitionId,
                        principalTable: "FormDefinitions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FormSubmissions_Users_SubmittedByUserId",
                        column: x => x.SubmittedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FieldOptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FormFieldId = table.Column<int>(type: "int", nullable: false),
                    OptionValue = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    OptionLabel = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FieldOptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FieldOptions_FormFields_FormFieldId",
                        column: x => x.FormFieldId,
                        principalTable: "FormFields",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FieldValidationRules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FormFieldId = table.Column<int>(type: "int", nullable: false),
                    RuleType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    RuleValue = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FieldValidationRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FieldValidationRules_FormFields_FormFieldId",
                        column: x => x.FormFieldId,
                        principalTable: "FormFields",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FormSubmissionValues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FormSubmissionId = table.Column<int>(type: "int", nullable: false),
                    FormFieldId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormSubmissionValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormSubmissionValues_FormFields_FormFieldId",
                        column: x => x.FormFieldId,
                        principalTable: "FormFields",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FormSubmissionValues_FormSubmissions_FormSubmissionId",
                        column: x => x.FormSubmissionId,
                        principalTable: "FormSubmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "FormDefinitions",
                columns: new[] { "Id", "CreatedAt", "FormKey", "IsActive", "SectionTitle", "UpdatedAt", "Version" },
                values: new object[] { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "claim-details-v1", true, "CLAIM DETAILS", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1 });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "PasswordHash", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "$2b$11$ksBV1j6JnUj3BgIKdrUKzO9LLchR4kPDv2gwtz3PZhdTYN0p8/R7q", "admin" },
                    { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "$2b$11$ksBV1j6JnUj3BgIKdrUKzO9LLchR4kPDv2gwtz3PZhdTYN0p8/R7q", "jane.doe" },
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "$2b$11$ksBV1j6JnUj3BgIKdrUKzO9LLchR4kPDv2gwtz3PZhdTYN0p8/R7q", "john.smith" }
                });

            migrationBuilder.InsertData(
                table: "FormFields",
                columns: new[] { "Id", "ColumnSpan", "DefaultValue", "DisplayOrder", "FieldKey", "FormDefinitionId", "InputType", "IsActive", "IsRequired", "Label", "OptionsSource", "Placeholder" },
                values: new object[,]
                {
                    { 1, 1, null, 1, "imageNo", 1, "text", true, true, "Image No", null, null },
                    { 2, 1, null, 2, "taxId", 1, "text", true, true, "Tax ID", null, "Enter Tax ID" },
                    { 3, 1, null, 3, "providerType", 1, "dropdown", true, true, "Provider Type", null, null }
                });

            migrationBuilder.InsertData(
                table: "FormFields",
                columns: new[] { "Id", "ColumnSpan", "DefaultValue", "DisplayOrder", "FieldKey", "FormDefinitionId", "InputType", "IsActive", "Label", "OptionsSource", "Placeholder" },
                values: new object[,]
                {
                    { 4, 1, "Karnataka", 4, "state", 1, "dropdown", true, "State", null, null },
                    { 5, 2, null, 5, "remarks", 1, "textarea", true, "Remarks", null, "Optional notes…" }
                });

            migrationBuilder.InsertData(
                table: "FormFields",
                columns: new[] { "Id", "ColumnSpan", "DefaultValue", "DisplayOrder", "FieldKey", "FormDefinitionId", "InputType", "IsActive", "IsRequired", "Label", "OptionsSource", "Placeholder" },
                values: new object[] { 6, 1, "Complete", 6, "outcome", 1, "dropdown", true, true, "Outcome", null, null });

            migrationBuilder.InsertData(
                table: "FormFields",
                columns: new[] { "Id", "ColumnSpan", "DefaultValue", "DisplayOrder", "FieldKey", "FormDefinitionId", "InputType", "IsActive", "Label", "OptionsSource", "Placeholder" },
                values: new object[] { 7, 1, null, 7, "assignedTo", 1, "dropdown", true, "Assigned To", "users", "Select user" });

            migrationBuilder.InsertData(
                table: "FieldOptions",
                columns: new[] { "Id", "DisplayOrder", "FormFieldId", "OptionLabel", "OptionValue" },
                values: new object[,]
                {
                    { 1, 1, 3, null, "Non PAR" },
                    { 2, 2, 3, null, "PAR" },
                    { 3, 1, 4, null, "Karnataka" },
                    { 4, 2, 4, null, "Maharashtra" },
                    { 5, 3, 4, null, "Tamil Nadu" },
                    { 6, 1, 6, null, "Complete" },
                    { 7, 2, 6, null, "Pending" },
                    { 8, 3, 6, null, "Rejected" }
                });

            migrationBuilder.InsertData(
                table: "FieldValidationRules",
                columns: new[] { "Id", "ErrorMessage", "FormFieldId", "RuleType", "RuleValue" },
                values: new object[,]
                {
                    { 1, "Image No must be 30 characters or fewer", 1, "maxLength", "30" },
                    { 2, "Tax ID must be exactly 9 digits", 2, "regex", "^[0-9]{9}$" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_FieldOptions_Field_Order",
                table: "FieldOptions",
                columns: new[] { "FormFieldId", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_FieldValidationRules_Field",
                table: "FieldValidationRules",
                column: "FormFieldId");

            migrationBuilder.CreateIndex(
                name: "UQ_FormDefinitions_Key_Version",
                table: "FormDefinitions",
                columns: new[] { "FormKey", "Version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FormFields_Form_Order",
                table: "FormFields",
                columns: new[] { "FormDefinitionId", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "UQ_FormFields_Form_Key",
                table: "FormFields",
                columns: new[] { "FormDefinitionId", "FieldKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FormSubmissions_FormDefinitionId",
                table: "FormSubmissions",
                column: "FormDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_FormSubmissions_SubmittedByUserId",
                table: "FormSubmissions",
                column: "SubmittedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FormSubmissionValues_FormFieldId",
                table: "FormSubmissionValues",
                column: "FormFieldId");

            migrationBuilder.CreateIndex(
                name: "IX_FormSubmissionValues_Submission",
                table: "FormSubmissionValues",
                column: "FormSubmissionId");

            migrationBuilder.CreateIndex(
                name: "UQ_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FieldOptions");

            migrationBuilder.DropTable(
                name: "FieldValidationRules");

            migrationBuilder.DropTable(
                name: "FormSubmissionValues");

            migrationBuilder.DropTable(
                name: "FormFields");

            migrationBuilder.DropTable(
                name: "FormSubmissions");

            migrationBuilder.DropTable(
                name: "FormDefinitions");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
