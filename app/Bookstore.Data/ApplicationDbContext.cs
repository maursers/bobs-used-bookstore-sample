using Bookstore.Domain.Addresses;
using Bookstore.Domain.Books;
using Bookstore.Domain.Carts;
using Bookstore.Domain.Customers;
using Bookstore.Domain.Offers;
using Bookstore.Domain.Orders;
using Bookstore.Domain.ReferenceData;
using Microsoft.EntityFrameworkCore;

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
            // Ignore base Entity audit properties not present in the PostgreSQL schema
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                modelBuilder.Entity(entityType.ClrType).Ignore("CreatedBy");
                modelBuilder.Entity(entityType.ClrType).Ignore("CreatedOn");
                modelBuilder.Entity(entityType.ClrType).Ignore("UpdatedOn");
                modelBuilder.Entity(entityType.ClrType).Ignore("RowVersion");
            }

            // Customer
            modelBuilder.Entity<Customer>().ToTable("customer", "bobsbookstore_dbo");
            modelBuilder.Entity<Customer>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<Customer>().Property(e => e.Sub).HasColumnName("sub");
            modelBuilder.Entity<Customer>().Property(e => e.Username).HasColumnName("name");
            modelBuilder.Entity<Customer>().Property(e => e.Email).HasColumnName("email");
            modelBuilder.Entity<Customer>().Ignore(e => e.FirstName);
            modelBuilder.Entity<Customer>().Ignore(e => e.LastName);
            modelBuilder.Entity<Customer>().Ignore(e => e.DateOfBirth);
            modelBuilder.Entity<Customer>().Ignore(e => e.Phone);

            // Address
            modelBuilder.Entity<Address>().ToTable("address", "bobsbookstore_dbo");
            modelBuilder.Entity<Address>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<Address>().Property(e => e.CustomerId).HasColumnName("customerid");
            modelBuilder.Entity<Address>().Property(e => e.AddressLine1).HasColumnName("street");
            modelBuilder.Entity<Address>().Property(e => e.City).HasColumnName("city");
            modelBuilder.Entity<Address>().Property(e => e.State).HasColumnName("state");
            modelBuilder.Entity<Address>().Property(e => e.ZipCode).HasColumnName("zipcode");
            modelBuilder.Entity<Address>().Property(e => e.Country).HasColumnName("country");
            modelBuilder.Entity<Address>().Ignore(e => e.AddressLine2);
            modelBuilder.Entity<Address>().Ignore(e => e.IsActive);

            // Book
            modelBuilder.Entity<Book>().ToTable("book", "bobsbookstore_dbo");
            modelBuilder.Entity<Book>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<Book>().Property(e => e.Name).HasColumnName("title");
            modelBuilder.Entity<Book>().Property(e => e.Author).HasColumnName("author");
            modelBuilder.Entity<Book>().Property(e => e.ISBN).HasColumnName("isbn");
            modelBuilder.Entity<Book>().Property(e => e.Price).HasColumnName("price");
            modelBuilder.Entity<Book>().Property(e => e.PublisherId).HasColumnName("publisherid");
            modelBuilder.Entity<Book>().Property(e => e.BookTypeId).HasColumnName("booktypeid");
            modelBuilder.Entity<Book>().Property(e => e.GenreId).HasColumnName("genreid");
            modelBuilder.Entity<Book>().Property(e => e.ConditionId).HasColumnName("conditionid");
            modelBuilder.Entity<Book>().Property(e => e.CoverImageUrl).HasColumnName("imageurl");
            modelBuilder.Entity<Book>().Ignore(e => e.Year);
            modelBuilder.Entity<Book>().Ignore(e => e.Summary);
            modelBuilder.Entity<Book>().Ignore(e => e.Quantity);

            // Orders
            modelBuilder.Entity<Order>().ToTable("orders", "bobsbookstore_dbo");
            modelBuilder.Entity<Order>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<Order>().Property(e => e.CustomerId).HasColumnName("customerid");
            modelBuilder.Entity<Order>().Property(e => e.AddressId).HasColumnName("addressid");
            modelBuilder.Entity<Order>().Ignore(e => e.DeliveryDate);
            modelBuilder.Entity<Order>().Ignore(e => e.OrderStatus);

            // OrderItem
            modelBuilder.Entity<OrderItem>().ToTable("orderitem", "bobsbookstore_dbo");
            modelBuilder.Entity<OrderItem>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<OrderItem>().Property(e => e.OrderId).HasColumnName("orderid");
            modelBuilder.Entity<OrderItem>().Property(e => e.BookId).HasColumnName("bookid");
            modelBuilder.Entity<OrderItem>().Property(e => e.Quantity).HasColumnName("quantity");

            // ShoppingCart
            modelBuilder.Entity<ShoppingCart>().ToTable("shoppingcart", "bobsbookstore_dbo");
            modelBuilder.Entity<ShoppingCart>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<ShoppingCart>().Ignore(e => e.CorrelationId);

            // ShoppingCartItem
            modelBuilder.Entity<ShoppingCartItem>().ToTable("shoppingcartitem", "bobsbookstore_dbo");
            modelBuilder.Entity<ShoppingCartItem>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<ShoppingCartItem>().Property(e => e.ShoppingCartId).HasColumnName("shoppingcartid");
            modelBuilder.Entity<ShoppingCartItem>().Property(e => e.BookId).HasColumnName("bookid");
            modelBuilder.Entity<ShoppingCartItem>().Property(e => e.Quantity).HasColumnName("quantity");
            modelBuilder.Entity<ShoppingCartItem>().Ignore(e => e.WantToBuy);

            // Offer
            modelBuilder.Entity<Offer>().ToTable("offer", "bobsbookstore_dbo");
            modelBuilder.Entity<Offer>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<Offer>().Property(e => e.BookName).HasColumnName("title");
            modelBuilder.Entity<Offer>().Property(e => e.Author).HasColumnName("author");
            modelBuilder.Entity<Offer>().Property(e => e.ISBN).HasColumnName("isbn");
            modelBuilder.Entity<Offer>().Property(e => e.BookPrice).HasColumnName("price");
            modelBuilder.Entity<Offer>().Property(e => e.PublisherId).HasColumnName("publisherid");
            modelBuilder.Entity<Offer>().Property(e => e.BookTypeId).HasColumnName("booktypeid");
            modelBuilder.Entity<Offer>().Property(e => e.GenreId).HasColumnName("genreid");
            modelBuilder.Entity<Offer>().Property(e => e.ConditionId).HasColumnName("conditionid");
            modelBuilder.Entity<Offer>().Property(e => e.CustomerId).HasColumnName("customerid");
            modelBuilder.Entity<Offer>().Ignore(e => e.FrontUrl);
            modelBuilder.Entity<Offer>().Ignore(e => e.Summary);
            modelBuilder.Entity<Offer>().Ignore(e => e.OfferStatus);
            modelBuilder.Entity<Offer>().Ignore(e => e.Comment);

            // ReferenceData
            modelBuilder.Entity<ReferenceDataItem>().ToTable("referencedata", "bobsbookstore_dbo");
            modelBuilder.Entity<ReferenceDataItem>().Property(e => e.Id).HasColumnName("id");
            modelBuilder.Entity<ReferenceDataItem>().Property(e => e.DataType).HasColumnName("type");
            modelBuilder.Entity<ReferenceDataItem>().Property(e => e.Text).HasColumnName("value");

            // Relationships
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

            PopulateDatabase(modelBuilder);

            base.OnModelCreating(modelBuilder);
        }
    }
}