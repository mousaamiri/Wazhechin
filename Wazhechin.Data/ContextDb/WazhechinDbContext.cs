using Microsoft.EntityFrameworkCore;
using Wazhechin.Model;

namespace Wazhechin.Data.ContextDb
{
    public class WazhechinDbContext(DbContextOptions<WazhechinDbContext> options) : DbContext(options)
    {
        public DbSet<BookCategory> BookCategories { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<BookAuthor> BookAuthors { get; set; }

        public DbSet<Book> Books { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<MemberAddress> MemberAddresses { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.EnableSensitiveDataLogging();
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed Data
            modelBuilder.Entity<BookCategory>().HasData(SeedData.BookCategories);
            modelBuilder.Entity<Author>().HasData(SeedData.Authors);
            modelBuilder.Entity<Book>().HasData(SeedData.Books);
            modelBuilder.Entity<Member>().HasData(SeedData.Members);
            modelBuilder.Entity<MemberAddress>().HasData(SeedData.MemberAddresses);
            modelBuilder.Entity<Loan>().HasData(
                SeedData.Loans.Select(x => new Loan
                {
                    Id = x.Id,
                    BookId = x.BookId, // فقط BookId
                    MemberId = x.MemberId, // فقط MemberId
                    LoanDate = x.LoanDate,
                    ReturnDate = x.ReturnDate
                })
            );
            modelBuilder.Entity<BookAuthor>().HasData(SeedData.BookAuthors);


            //Relation for => Book and BookCategory
            modelBuilder.Entity<BookCategory>()
                .HasMany(bc => bc.Books)
                .WithOne()
                .HasForeignKey(b => b.BookCategoryId);

            //Many to many relation for Book & Author
            modelBuilder.Entity<BookAuthor>()
                .HasKey(ba => new { ba.BookId, ba.AuthorId });

            modelBuilder.Entity<BookAuthor>()
                .HasOne(ba => ba.Book)
                .WithMany(ba=>ba.BookAuthors)
                .HasForeignKey(ba => ba.BookId);

            modelBuilder.Entity<BookAuthor>()
                .HasOne(ba => ba.Author)
                .WithMany(ba=>ba.BookAuthors)
                .HasForeignKey(ba => ba.AuthorId);


            //Relations of Loan 
            modelBuilder.Entity<Loan>()
                .HasKey(l =>l.Id);
            
            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Book)
                .WithMany()
                .HasForeignKey(l => l.BookId);

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Member)
                .WithMany(m => m.Loans)
                .HasForeignKey(l => l.MemberId);
            
            // One to One Relation for MemberAddress & Member
            modelBuilder.Entity<Member>()
                .HasOne(m => m.MemberAddress)
                .WithOne(ma => ma.Member)
                .HasForeignKey<MemberAddress>(ma => ma.MemberId);
        }
    }
}