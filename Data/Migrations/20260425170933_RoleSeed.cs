using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication3.Data.Migrations
{
    /// <inheritdoc />
    public partial class RoleSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("INSERT INTO [dbo].[AspNetUsers]([Id],[UserName],[NormalizedUserName],[Email],[NormalizedEmail],[EmailConfirmed],[PasswordHash],[SecurityStamp],[ConcurrencyStamp],[PhoneNumber],[PhoneNumberConfirmed],[TwoFactorEnabled],[LockoutEnd],[LockoutEnabled],[AccessFailedCount],[FirstName],[LastName])\r\n     VALUES('7b196545-5b86-4a9e-b393-add7dd457c81','test@test.com','TEST@TEST.COM','test@test.com','TEST@TEST.COM',0,'AQAAAAIAAYagAAAAEAW2phElZN4SkWNLg8wx5EnHrAe5Dxb1u75eEN5UTMnRq4wNLybH5emS5luTj/0uhg==','O3FCHGUJEKGYJ6WYK2ZFI2SEQEL3UICY','27f229b2-834d-4ce9-9c4b-564b4857f7ee',null,0,0,null,1,0,'Ahmed','Hassan')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM [dbo].[AspNetUsers]WHERE Id = '7b196545-5b86-4a9e-b393-add7dd457c81'");
        }
    }
}
