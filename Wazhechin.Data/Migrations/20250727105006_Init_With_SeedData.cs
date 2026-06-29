using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Wazhechin.Data.Migrations
{
    /// <inheritdoc />
    public partial class Init_With_SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Pseudonym = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BookCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NationalCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Mobile = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    PasswordSalt = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Isbn = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    BookCategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Books_BookCategories_BookCategoryId",
                        column: x => x.BookCategoryId,
                        principalTable: "BookCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MemberAddresses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    MemberId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberAddresses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MemberAddresses_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BookAuthors",
                columns: table => new
                {
                    BookId = table.Column<int>(type: "int", nullable: false),
                    AuthorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookAuthors", x => new { x.BookId, x.AuthorId });
                    table.ForeignKey(
                        name: "FK_BookAuthors_Authors_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Authors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookAuthors_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Loans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoanDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BookId = table.Column<int>(type: "int", nullable: false),
                    MemberId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Loans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Loans_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Loans_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "Id", "FirstName", "LastName", "Pseudonym" },
                values: new object[,]
                {
                    { 1, "آنتوان", "دو سنت-اگزوپری", null },
                    { 2, "جورج", "اورول", null },
                    { 3, "حسن", "پیرنیا", "مشیرالدوله" },
                    { 4, "مایکل", "تالبوت", null },
                    { 5, "حافظ", "شیرازی", "حافظ" },
                    { 6, "مارک", "تواین", "مارک تواین" },
                    { 7, "اروین", "یالوم", null },
                    { 8, "مارتین", "سلیگمن", null },
                    { 9, "محمدحسین", "طباطبایی", "علامه طباطبایی" },
                    { 10, "والتر", "آیزاکسون", null }
                });

            migrationBuilder.InsertData(
                table: "BookCategories",
                columns: new[] { "Id", "Description", "Title" },
                values: new object[,]
                {
                    { 1, "دسته بندی نشده", "دسته بندی نشده" },
                    { 2, "کتاب‌های مرتبط با علم و تخیل", "علمی-تخیلی" },
                    { 3, "کتاب‌های تاریخی و مستند", "تاریخی" },
                    { 4, "مجموعه‌های شعر و ادبیات", "شعر" },
                    { 5, "زندگینامه افراد برجسته", "زندگینامه" },
                    { 6, "داستان‌های بلند و رمان‌های ادبی", "رمان" }
                });

            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "Id", "FirstName", "LastName", "Mobile", "NationalCode" },
                values: new object[,]
                {
                    { 1, "علی", "رضایی", "09123456789", "1234567890" },
                    { 2, "زهرا", "محمدی", "09123456780", "1234567891" },
                    { 3, "محمد", "کریمی", "09123456781", "1234567892" },
                    { 4, "فاطمه", "حسینی", "09123456782", "1234567893" },
                    { 5, "حسین", "نوری", "09123456783", "1234567894" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "BookCategoryId", "Description", "Isbn", "Stock", "Title" },
                values: new object[,]
                {
                    { 1, 1, "داستان کودکانه و فلسفی", "1234567890", 5, "شازده کوچولو" },
                    { 2, 2, "رمان دیستوپیایی", "1234567891", 3, "1984" },
                    { 3, 3, "مستند تاریخی", "1234567892", 2, "تاریخ ایران باستان" },
                    { 4, 2, "کتاب علمی", "1234567893", 4, "جهان هولوگرافیک" },
                    { 5, 4, "مجموعه شعر", "1234567894", 6, "دیوان حافظ" },
                    { 6, 1, "داستان کودکانه", "1234567895", 3, "ماجراهای تام سایر" },
                    { 7, 1, "رمان فلسفی", "1234567896", 5, "وقتی نیچه گریست" },
                    { 8, 2, "کتاب روان‌شناسی", "1234567897", 4, "روان‌شناسی مثبت" },
                    { 9, 5, "کتاب مذهبی", "1234567898", 3, "تفسیر المیزان" },
                    { 10, 5, "زندگینامه", "1234567899", 2, "استیو جابز" },
                    { 11, 2, "رمان سیاسی", "1234567900", 4, "قلعه حیوانات" },
                    { 12, 1, "داستان‌های عامیانه", "1234567901", 5, "هزار و یک شب" },
                    { 13, 3, "مستند تاریخی", "1234567902", 3, "تاریخ مشروطه ایران" },
                    { 14, 4, "مجموعه شعر", "1234567903", 4, "غزل‌های سعدی" },
                    { 15, 5, "زندگینامه", "1234567904", 2, "بنجامین فرانکلین" }
                });

            migrationBuilder.InsertData(
                table: "MemberAddresses",
                columns: new[] { "Id", "Address", "City", "MemberId", "PostalCode" },
                values: new object[,]
                {
                    { 1, "خیابان آزادی، کوچه 1", "تهران", 1, "1234567890" },
                    { 2, "خیابان چهارباغ، کوچه 2", "اصفهان", 2, "1234567891" },
                    { 3, "خیابان زند، کوچه 3", "شیراز", 3, "1234567892" },
                    { 4, "خیابان امام رضا، کوچه 4", "مشهد", 4, "1234567893" },
                    { 5, "خیابان ولیعصر، کوچه 5", "تبریز", 5, "1234567894" }
                });

            migrationBuilder.InsertData(
                table: "BookAuthors",
                columns: new[] { "AuthorId", "BookId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 2 },
                    { 3, 3 },
                    { 4, 4 },
                    { 5, 5 },
                    { 6, 6 },
                    { 7, 7 },
                    { 8, 8 },
                    { 9, 9 },
                    { 10, 10 },
                    { 2, 11 },
                    { 1, 12 },
                    { 3, 13 },
                    { 5, 14 },
                    { 10, 15 }
                });

            migrationBuilder.InsertData(
                table: "Loans",
                columns: new[] { "Id", "BookId", "LoanDate", "MemberId", "ReturnDate" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 6, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null },
                    { 2, 2, new DateTime(2025, 6, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 3, new DateTime(2025, 6, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null },
                    { 4, 4, new DateTime(2025, 6, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2025, 7, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 5, new DateTime(2025, 6, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null },
                    { 6, 6, new DateTime(2025, 6, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2025, 7, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, 7, new DateTime(2025, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null },
                    { 8, 8, new DateTime(2025, 6, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2025, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, 9, new DateTime(2025, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null },
                    { 10, 10, new DateTime(2025, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, new DateTime(2025, 7, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, 11, new DateTime(2025, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null },
                    { 12, 12, new DateTime(2025, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2025, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 13, 13, new DateTime(2025, 6, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null },
                    { 14, 14, new DateTime(2025, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 15, 15, new DateTime(2025, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookAuthors_AuthorId",
                table: "BookAuthors",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_BookCategoryId",
                table: "Books",
                column: "BookCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_Isbn",
                table: "Books",
                column: "Isbn",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Loans_BookId",
                table: "Loans",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Loans_MemberId",
                table: "Loans",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberAddresses_MemberId",
                table: "MemberAddresses",
                column: "MemberId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Members_Mobile",
                table: "Members",
                column: "Mobile",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Members_NationalCode",
                table: "Members",
                column: "NationalCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserName",
                table: "Users",
                column: "UserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookAuthors");

            migrationBuilder.DropTable(
                name: "Loans");

            migrationBuilder.DropTable(
                name: "MemberAddresses");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Authors");

            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Members");

            migrationBuilder.DropTable(
                name: "BookCategories");
        }
    }
}
