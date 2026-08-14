using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SupportTicket.Infrastructure.Migrations;

public partial class AddUserPasswordHash : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "PasswordHash",
            table: "Users",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "");

        migrationBuilder.Sql("""
            UPDATE Users
            SET PasswordHash =
                CASE Email
                    WHEN 'admin@supporttickets.local'
                        THEN '100000.tJnWnLFCodVZc/pImeW2ew==.X6JVtC0wOdXaL6ZzvSm72Dj1pvChWwsdDSDI+mpdzKA='
                    WHEN 'agent@supporttickets.local'
                        THEN '100000.t7Pyi1py7aT6R9/3ISxcHg==.041KhHHJIDwYu3pDcLxYQgnQjDOhi6TboNnXPzGfE0g='
                    WHEN 'customer@supporttickets.local'
                        THEN '100000.2Ie5cpQza+nEJ7+tJW8SFg==.e0IChhpzjCoqnLZSXl1uF3Ndj8d+eKF6JgXOzSg3cjE='
                END
            WHERE Email IN
            (
                'admin@supporttickets.local',
                'agent@supporttickets.local',
                'customer@supporttickets.local'
            );
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "PasswordHash",
            table: "Users");
    }
}