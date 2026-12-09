using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class Lab11RolesAndAuth : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "users_role_check",
                table: "users");

            migrationBuilder.AddColumn<string>(
                name: "password_hash",
                table: "users",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(
                """
                UPDATE users
                SET login = CASE id
                        WHEN 1 THEN 'student.one'
                        WHEN 2 THEN 'teacher.one'
                        WHEN 3 THEN 'sysadmin.one'
                        WHEN 4 THEN 'sysadmin.two'
                    END,
                    full_name = CASE id
                        WHEN 1 THEN 'Студент'
                        WHEN 2 THEN 'Преподаватель'
                        WHEN 3 THEN 'Системный администратор'
                        WHEN 4 THEN 'Второй системный администратор'
                    END,
                    role = CASE id
                        WHEN 1 THEN 'student'
                        WHEN 2 THEN 'teacher'
                        WHEN 3 THEN 'sysadmin'
                        WHEN 4 THEN 'sysadmin'
                    END
                WHERE id BETWEEN 1 AND 4;
                """);

            migrationBuilder.AddCheckConstraint(
                name: "users_role_check",
                table: "users",
                sql: "role IN ('sysadmin', 'student', 'teacher')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "users_role_check",
                table: "users");

            migrationBuilder.Sql(
                """
                UPDATE users
                SET login = CASE id
                        WHEN 1 THEN 'requester.one'
                        WHEN 2 THEN 'requester.two'
                        WHEN 3 THEN 'it.technician'
                        WHEN 4 THEN 'it.manager'
                    END,
                    full_name = CASE id
                        WHEN 1 THEN 'Сотрудник главного корпуса'
                        WHEN 2 THEN 'Сотрудник библиотеки'
                        WHEN 3 THEN 'Специалист ИТ-службы'
                        WHEN 4 THEN 'Руководитель ИТ-службы'
                    END,
                    role = CASE id
                        WHEN 1 THEN 'Requester'
                        WHEN 2 THEN 'Requester'
                        WHEN 3 THEN 'Technician'
                        WHEN 4 THEN 'Manager'
                    END
                WHERE id BETWEEN 1 AND 4;
                """);

            migrationBuilder.DropColumn(
                name: "password_hash",
                table: "users");

            migrationBuilder.AddCheckConstraint(
                name: "users_role_check",
                table: "users",
                sql: "role IN ('Requester', 'Technician', 'Manager')");
        }
    }
}
