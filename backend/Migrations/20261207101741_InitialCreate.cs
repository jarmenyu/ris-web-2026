using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "buildings",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("buildings_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "lifts",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    name = table.Column<string>(type: "text", nullable: false),
                    building_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("lifts_pkey", x => x.id);
                    table.ForeignKey(
                        name: "lifts_building_id_fkey",
                        column: x => x.building_id,
                        principalTable: "buildings",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    login = table.Column<string>(type: "text", nullable: false),
                    full_name = table.Column<string>(type: "text", nullable: false),
                    role = table.Column<string>(type: "text", nullable: false),
                    building_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("users_pkey", x => x.id);
                    table.CheckConstraint("users_building_check", "(role = 'Watchman') = (building_id IS NOT NULL)");
                    table.CheckConstraint("users_role_check", "role IN ('Watchman', 'Master', 'Mechanic')");
                    table.ForeignKey(
                        name: "users_building_id_fkey",
                        column: x => x.building_id,
                        principalTable: "buildings",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "lift_requests",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    number = table.Column<string>(type: "text", nullable: false),
                    title = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "New"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    lift_id = table.Column<int>(type: "integer", nullable: false),
                    created_by_user_id = table.Column<int>(type: "integer", nullable: false),
                    assignee_user_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("lift_requests_pkey", x => x.id);
                    table.CheckConstraint("lift_requests_assignee_check", "status NOT IN ('InProgress', 'Closed') OR assignee_user_id IS NOT NULL");
                    table.CheckConstraint("lift_requests_description_check", "char_length(btrim(description)) >= 10");
                    table.CheckConstraint("lift_requests_status_check", "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
                    table.CheckConstraint("lift_requests_title_check", "char_length(btrim(title)) >= 5");
                    table.ForeignKey(
                        name: "lift_requests_assignee_user_id_fkey",
                        column: x => x.assignee_user_id,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "lift_requests_created_by_user_id_fkey",
                        column: x => x.created_by_user_id,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "lift_requests_lift_id_fkey",
                        column: x => x.lift_id,
                        principalTable: "lifts",
                        principalColumn: "id");
                });

            migrationBuilder.InsertData(
                table: "buildings",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 1, "Корпус А" },
                    { 2, "Корпус Д" }
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "building_id", "full_name", "login", "role" },
                values: new object[,]
                {
                    { 5, null, "Игорь Кузнецов", "master", "Master" },
                    { 7, null, "Алексей Иванов", "mechanic", "Mechanic" },
                    { 8, null, "Дмитрий Смирнов", "mechanic-2", "Mechanic" }
                });

            migrationBuilder.InsertData(
                table: "lifts",
                columns: new[] { "id", "building_id", "name" },
                values: new object[,]
                {
                    { 1, 1, "Лифт №1" },
                    { 2, 2, "Лифт №2" }
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "building_id", "full_name", "login", "role" },
                values: new object[,]
                {
                    { 3, 1, "Мария Петрова", "watchman-a", "Watchman" },
                    { 4, 2, "Анна Волкова", "watchman-d", "Watchman" }
                });

            migrationBuilder.CreateIndex(
                name: "buildings_name_key",
                table: "buildings",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "lift_requests_assignee_user_id_idx",
                table: "lift_requests",
                column: "assignee_user_id");

            migrationBuilder.CreateIndex(
                name: "lift_requests_created_by_user_id_idx",
                table: "lift_requests",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "lift_requests_lift_id_idx",
                table: "lift_requests",
                column: "lift_id");

            migrationBuilder.CreateIndex(
                name: "lift_requests_number_key",
                table: "lift_requests",
                column: "number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "lift_requests_status_idx",
                table: "lift_requests",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "lifts_building_name_unique",
                table: "lifts",
                columns: new[] { "building_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "users_building_id_idx",
                table: "users",
                column: "building_id");

            migrationBuilder.CreateIndex(
                name: "users_login_key",
                table: "users",
                column: "login",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "lift_requests");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "lifts");

            migrationBuilder.DropTable(
                name: "buildings");
        }
    }
}
