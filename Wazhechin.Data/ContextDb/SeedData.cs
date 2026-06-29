using Wazhechin.Model;

namespace Wazhechin.Data.ContextDb
{
    public static class SeedData
    {
        public static List<BookCategory> BookCategories => new List<BookCategory>
        {
            new BookCategory { Id = 1, Title = "دسته بندی نشده", Description = "دسته بندی نشده" },
            new BookCategory { Id = 2, Title = "علمی-تخیلی", Description = "کتاب‌های مرتبط با علم و تخیل" },
            new BookCategory { Id = 3, Title = "تاریخی", Description = "کتاب‌های تاریخی و مستند" },
            new BookCategory { Id = 4, Title = "شعر", Description = "مجموعه‌های شعر و ادبیات" },
            new BookCategory { Id = 5, Title = "زندگینامه", Description = "زندگینامه افراد برجسته" },
            new BookCategory { Id = 6, Title = "رمان", Description = "داستان‌های بلند و رمان‌های ادبی" }
        };

        public static List<Author> Authors => new List<Author>
        {
            new Author { Id = 1, FirstName = "آنتوان", LastName = "دو سنت-اگزوپری", Pseudonym = null },
            new Author { Id = 2, FirstName = "جورج", LastName = "اورول", Pseudonym = null },
            new Author { Id = 3, FirstName = "حسن", LastName = "پیرنیا", Pseudonym = "مشیرالدوله" },
            new Author { Id = 4, FirstName = "مایکل", LastName = "تالبوت", Pseudonym = null },
            new Author { Id = 5, FirstName = "حافظ", LastName = "شیرازی", Pseudonym = "حافظ" },
            new Author { Id = 6, FirstName = "مارک", LastName = "تواین", Pseudonym = "مارک تواین" },
            new Author { Id = 7, FirstName = "اروین", LastName = "یالوم", Pseudonym = null },
            new Author { Id = 8, FirstName = "مارتین", LastName = "سلیگمن", Pseudonym = null },
            new Author { Id = 9, FirstName = "محمدحسین", LastName = "طباطبایی", Pseudonym = "علامه طباطبایی" },
            new Author { Id = 10, FirstName = "والتر", LastName = "آیزاکسون", Pseudonym = null }
        };

        public static List<Book> Books => new List<Book>
        {
            new Book { Id = 1, Title = "شازده کوچولو", Description = "داستان کودکانه و فلسفی", Isbn = "1234567890", Stock = 5, BookCategoryId = 1 },
            new Book { Id = 2, Title = "1984", Description = "رمان دیستوپیایی", Isbn = "1234567891", Stock = 3, BookCategoryId = 2 },
            new Book { Id = 3, Title = "تاریخ ایران باستان", Description = "مستند تاریخی", Isbn = "1234567892", Stock = 2, BookCategoryId = 3 },
            new Book { Id = 4, Title = "جهان هولوگرافیک", Description = "کتاب علمی", Isbn = "1234567893", Stock = 4, BookCategoryId = 2 },
            new Book { Id = 5, Title = "دیوان حافظ", Description = "مجموعه شعر", Isbn = "1234567894", Stock = 6, BookCategoryId = 4 },
            new Book { Id = 6, Title = "ماجراهای تام سایر", Description = "داستان کودکانه", Isbn = "1234567895", Stock = 3, BookCategoryId = 1 },
            new Book { Id = 7, Title = "وقتی نیچه گریست", Description = "رمان فلسفی", Isbn = "1234567896", Stock = 5, BookCategoryId = 1 },
            new Book { Id = 8, Title = "روان‌شناسی مثبت", Description = "کتاب روان‌شناسی", Isbn = "1234567897", Stock = 4, BookCategoryId = 2 },
            new Book { Id = 9, Title = "تفسیر المیزان", Description = "کتاب مذهبی", Isbn = "1234567898", Stock = 3, BookCategoryId = 5 },
            new Book { Id = 10, Title = "استیو جابز", Description = "زندگینامه", Isbn = "1234567899", Stock = 2, BookCategoryId = 5 },
            new Book { Id = 11, Title = "قلعه حیوانات", Description = "رمان سیاسی", Isbn = "1234567900", Stock = 4, BookCategoryId = 2 },
            new Book { Id = 12, Title = "هزار و یک شب", Description = "داستان‌های عامیانه", Isbn = "1234567901", Stock = 5, BookCategoryId = 1 },
            new Book { Id = 13, Title = "تاریخ مشروطه ایران", Description = "مستند تاریخی", Isbn = "1234567902", Stock = 3, BookCategoryId = 3 },
            new Book { Id = 14, Title = "غزل‌های سعدی", Description = "مجموعه شعر", Isbn = "1234567903", Stock = 4, BookCategoryId = 4 },
            new Book { Id = 15, Title = "بنجامین فرانکلین", Description = "زندگینامه", Isbn = "1234567904", Stock = 2, BookCategoryId = 5 }
        };

        public static List<Member> Members => new List<Member>
        {
            new Member { Id = 1, NationalCode = "1234567890", FirstName = "علی", LastName = "رضایی", Mobile = "09123456789" },
            new Member { Id = 2, NationalCode = "1234567891", FirstName = "زهرا", LastName = "محمدی", Mobile = "09123456780" },
            new Member { Id = 3, NationalCode = "1234567892", FirstName = "محمد", LastName = "کریمی", Mobile = "09123456781" },
            new Member { Id = 4, NationalCode = "1234567893", FirstName = "فاطمه", LastName = "حسینی", Mobile = "09123456782" },
            new Member { Id = 5, NationalCode = "1234567894", FirstName = "حسین", LastName = "نوری", Mobile = "09123456783" }
        };

        public static List<MemberAddress> MemberAddresses => new List<MemberAddress>
        {
            new MemberAddress { Id = 1, City = "تهران", Address = "خیابان آزادی، کوچه 1", PostalCode = "1234567890", MemberId = 1 },
            new MemberAddress { Id = 2, City = "اصفهان", Address = "خیابان چهارباغ، کوچه 2", PostalCode = "1234567891", MemberId = 2 },
            new MemberAddress { Id = 3, City = "شیراز", Address = "خیابان زند، کوچه 3", PostalCode = "1234567892", MemberId = 3 },
            new MemberAddress { Id = 4, City = "مشهد", Address = "خیابان امام رضا، کوچه 4", PostalCode = "1234567893", MemberId = 4 },
            new MemberAddress { Id = 5, City = "تبریز", Address = "خیابان ولیعصر، کوچه 5", PostalCode = "1234567894", MemberId = 5 }
        };

        public static List<BookAuthor> BookAuthors =>
            [
                new BookAuthor{ BookId  =  1, AuthorId = 1 }, // شازده کوچولو - آنتوان دو سنت-اگزوپری
                new BookAuthor{ BookId  =  2, AuthorId = 2 }, // 1984 - جورج اورول
                new BookAuthor{ BookId  =  3, AuthorId = 3 }, // تاریخ ایران باستان - حسن پیرنیا
                new BookAuthor{ BookId  =  4, AuthorId = 4 }, // جهان هولوگرافیک - مایکل تالبوت
                new BookAuthor{ BookId  =  5, AuthorId = 5 }, // دیوان حافظ - حافظ شیرازی
                new BookAuthor{ BookId  =  6, AuthorId = 6 }, // ماجراهای تام سایر - مارک تواین
                new BookAuthor{ BookId  =  7, AuthorId = 7 }, // وقتی نیچه گریست - اروین یالوم
                new BookAuthor{ BookId  =  8, AuthorId = 8 }, // روان‌شناسی مثبت - مارتین سلیگمن
                new BookAuthor{ BookId  =  9, AuthorId = 9 }, // تفسیر المیزان - محمدحسین طباطبایی
                new BookAuthor{ BookId  = 10, AuthorId = 10 }, // استیو جابز - والتر آیزاکسون
                new BookAuthor{ BookId  = 11, AuthorId = 2 }, // قلعه حیوانات - جورج اورول
                new BookAuthor{ BookId  = 12, AuthorId = 1 }, // هزار و یک شب - نویسنده ناشناس، اینجا به طور نمونه
                new BookAuthor{ BookId  = 13, AuthorId = 3 }, // تاریخ مشروطه ایران - حسن پیرنیا
                new BookAuthor{ BookId  = 14, AuthorId = 5 }, // غزل‌های سعدی - سعدی (اینجا حافظ به طور نمونه)
                new BookAuthor{ BookId  = 15, AuthorId = 10 } // بنجامین فرانکلین - والتر آیزاکسون
            ];
            
        public static List<Loan> Loans => new List<Loan>
        {
            new Loan { Id=1,  BookId = 1, MemberId = 1, LoanDate = new DateTime(2025, 6, 26), ReturnDate = null },
            new Loan { Id=2,  BookId = 2, MemberId = 2, LoanDate = new DateTime(2025, 6, 16), ReturnDate = new DateTime(2025, 7, 1) },
            new Loan { Id=3,  BookId = 3, MemberId = 3, LoanDate = new DateTime(2025, 6, 21), ReturnDate = null },
            new Loan { Id=4,  BookId = 4, MemberId = 4, LoanDate = new DateTime(2025, 6, 28), ReturnDate = new DateTime(2025, 7, 4) },
            new Loan { Id=5,  BookId = 5, MemberId = 5, LoanDate = new DateTime(2025, 6, 11), ReturnDate = null },
            new Loan { Id=6,  BookId = 6, MemberId = 1, LoanDate = new DateTime(2025, 6, 24), ReturnDate = new DateTime(2025, 7, 3) },
            new Loan { Id=7,  BookId = 7, MemberId = 2, LoanDate = new DateTime(2025, 6, 18), ReturnDate = null },
            new Loan { Id=8,  BookId = 8, MemberId = 3, LoanDate = new DateTime(2025, 6, 29), ReturnDate = new DateTime(2025, 7, 5) },
            new Loan { Id=9,  BookId = 9, MemberId = 4, LoanDate = new DateTime(2025, 6, 6), ReturnDate = null },
            new Loan { Id=10, BookId = 10, MemberId = 5, LoanDate = new DateTime(2025, 6, 27), ReturnDate = new DateTime(2025, 7, 2) },
            new Loan { Id=11, BookId = 11, MemberId = 1, LoanDate = new DateTime(2025, 6, 20), ReturnDate = null },
            new Loan { Id=12, BookId = 12, MemberId = 2, LoanDate = new DateTime(2025, 6, 15), ReturnDate = new DateTime(2025, 6, 30) },
            new Loan { Id=13, BookId = 13, MemberId = 3, LoanDate = new DateTime(2025, 6, 22), ReturnDate = null },
            new Loan { Id=14, BookId = 14, MemberId = 4, LoanDate = new DateTime(2025, 6, 25), ReturnDate = new DateTime(2025, 7, 1) },
            new Loan { Id=15, BookId = 15, MemberId = 5, LoanDate = new DateTime(2025, 6, 10), ReturnDate = null }
        };
    }
}