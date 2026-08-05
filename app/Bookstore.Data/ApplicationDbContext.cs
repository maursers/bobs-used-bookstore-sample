using Bookstore.Domain.Addresses;
using Bookstore.Domain.Books;
using Bookstore.Domain.Carts;
using Bookstore.Domain.Customers;
using Bookstore.Domain.Offers;
using Bookstore.Domain.Orders;
using Bookstore.Domain.ReferenceData;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Bookstore.Data
{
    public partial class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() { }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Address> Address { get; set; }

        public DbSet<Book> Book { get; set; }

        public DbSet<Customer> Customer { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<ShoppingCart> ShoppingCart { get; set; }

        public DbSet<ShoppingCartItem> ShoppingCartItem { get; set; }

        public DbSet<OrderItem> OrderItem { get; set; }

        public DbSet<Offer> Offer { get; set; }

        public DbSet<ReferenceDataItem> ReferenceData { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>().HasIndex(x => x.Sub).IsUnique();

            modelBuilder.Entity<Book>().HasOne(x => x.Publisher).WithMany().HasForeignKey(x => x.PublisherId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Book>().HasOne(x => x.BookType).WithMany().HasForeignKey(x => x.BookTypeId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Book>().HasOne(x => x.Genre).WithMany().HasForeignKey(x => x.GenreId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Book>().HasOne(x => x.Condition).WithMany().HasForeignKey(x => x.ConditionId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Offer>().HasOne(x => x.Publisher).WithMany().HasForeignKey(x => x.PublisherId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Offer>().HasOne(x => x.BookType).WithMany().HasForeignKey(x => x.BookTypeId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Offer>().HasOne(x => x.Genre).WithMany().HasForeignKey(x => x.GenreId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Offer>().HasOne(x => x.Condition).WithMany().HasForeignKey(x => x.ConditionId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>().HasOne(x => x.Customer).WithMany().OnDelete(DeleteBehavior.Restrict);

            // Configure xmin as the concurrency token for all entities inheriting from Entity
            modelBuilder.Entity<Address>().UseXminAsConcurrencyToken();
            modelBuilder.Entity<Book>().UseXminAsConcurrencyToken();
            modelBuilder.Entity<Customer>().UseXminAsConcurrencyToken();
            modelBuilder.Entity<Order>().UseXminAsConcurrencyToken();
            modelBuilder.Entity<ShoppingCart>().UseXminAsConcurrencyToken();
            modelBuilder.Entity<ShoppingCartItem>().UseXminAsConcurrencyToken();
            modelBuilder.Entity<OrderItem>().UseXminAsConcurrencyToken();
            modelBuilder.Entity<Offer>().UseXminAsConcurrencyToken();
            modelBuilder.Entity<ReferenceDataItem>().UseXminAsConcurrencyToken();

            // Map entities to their target schema tables
            modelBuilder.Entity<Address>().ToTable("address", "mexsummitbobsbookstore_dbo");
            modelBuilder.Entity<Book>().ToTable("book", "mexsummitbobsbookstore_dbo");
            modelBuilder.Entity<Customer>().ToTable("customer", "mexsummitbobsbookstore_dbo");
            modelBuilder.Entity<Order>().ToTable("orders", "mexsummitbobsbookstore_dbo");
            modelBuilder.Entity<ShoppingCart>().ToTable("shoppingcart", "mexsummitbobsbookstore_dbo");
            modelBuilder.Entity<ShoppingCartItem>().ToTable("shoppingcartitem", "mexsummitbobsbookstore_dbo");
            modelBuilder.Entity<OrderItem>().ToTable("orderitem", "mexsummitbobsbookstore_dbo");
            modelBuilder.Entity<Offer>().ToTable("offer", "mexsummitbobsbookstore_dbo");
            modelBuilder.Entity<ReferenceDataItem>().ToTable("referencedata", "mexsummitbobsbookstore_dbo");

            // Explicit column name mappings for Address
            modelBuilder.Entity<Address>(e => {
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.CustomerId).HasColumnName("customerid");
                e.Property(x => x.AddressLine1).HasColumnName("street");
                e.Property(x => x.City).HasColumnName("city");
                e.Property(x => x.State).HasColumnName("state");
                e.Property(x => x.ZipCode).HasColumnName("zipcode");
                e.Property(x => x.Country).HasColumnName("country");
            });

            // Explicit column name mappings for Book
            modelBuilder.Entity<Book>(e => {
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.Name).HasColumnName("title");
                e.Property(x => x.Author).HasColumnName("author");
                e.Property(x => x.ISBN).HasColumnName("isbn");
                e.Property(x => x.Price).HasColumnName("price");
                e.Property(x => x.PublisherId).HasColumnName("publisherid");
                e.Property(x => x.BookTypeId).HasColumnName("booktypeid");
                e.Property(x => x.GenreId).HasColumnName("genreid");
                e.Property(x => x.ConditionId).HasColumnName("conditionid");
                e.Property(x => x.CoverImageUrl).HasColumnName("imageurl");
            });

            // Explicit column name mappings for Customer
            modelBuilder.Entity<Customer>(e => {
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.Sub).HasColumnName("sub");
                e.Property(x => x.Email).HasColumnName("email");
            });

            // Explicit column name mappings for Order
            modelBuilder.Entity<Order>(e => {
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.CustomerId).HasColumnName("customerid");
                e.Property(x => x.AddressId).HasColumnName("addressid");
                e.Property(x => x.OrderStatus).HasColumnName("status");
                e.Property(x => x.DeliveryDate).HasColumnName("orderdate");
            });

            // Explicit column name mappings for ShoppingCart
            modelBuilder.Entity<ShoppingCart>(e => {
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.CorrelationId).HasColumnName("correlationid");
            });

            // Explicit column name mappings for ShoppingCartItem
            modelBuilder.Entity<ShoppingCartItem>(e => {
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.ShoppingCartId).HasColumnName("shoppingcartid");
                e.Property(x => x.BookId).HasColumnName("bookid");
                e.Property(x => x.Quantity).HasColumnName("quantity");
                e.Property(x => x.WantToBuy).HasColumnName("wanttobuy");
            });

            // Explicit column name mappings for OrderItem
            modelBuilder.Entity<OrderItem>(e => {
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.OrderId).HasColumnName("orderid");
                e.Property(x => x.BookId).HasColumnName("bookid");
                e.Property(x => x.Quantity).HasColumnName("quantity");
            });

            // Explicit column name mappings for Offer
            modelBuilder.Entity<Offer>(e => {
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.BookName).HasColumnName("title");
                e.Property(x => x.Author).HasColumnName("author");
                e.Property(x => x.ISBN).HasColumnName("isbn");
                e.Property(x => x.BookPrice).HasColumnName("price");
                e.Property(x => x.PublisherId).HasColumnName("publisherid");
                e.Property(x => x.BookTypeId).HasColumnName("booktypeid");
                e.Property(x => x.GenreId).HasColumnName("genreid");
                e.Property(x => x.ConditionId).HasColumnName("conditionid");
                e.Property(x => x.CustomerId).HasColumnName("customerid");
                e.Property(x => x.OfferStatus).HasColumnName("status");
            });

            // Explicit column name mappings for ReferenceDataItem
            modelBuilder.Entity<ReferenceDataItem>(e => {
                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.DataType).HasColumnName("type");
                e.Property(x => x.Text).HasColumnName("value");
            });

            PopulateDatabase(modelBuilder);

            base.OnModelCreating(modelBuilder);
        }
    }
}
