namespace ECommerce.Models;
using Microsoft.EntityFrameworkCore;

public class ECommerceContext : DbContext
{

    public ECommerceContext() { }

    public ECommerceContext(DbContextOptions<ECommerceContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. User <-> Cart (One-to-One)
        modelBuilder.Entity<User>()
            .HasOne(u => u.Cart)
            .WithOne(c => c.User)
            .HasForeignKey<Cart>(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // 2. User <-> Orders (One-to-Many)
        modelBuilder.Entity<Order>()
            .HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // 3. Category <-> Product (One-to-Many)
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId);

        // 4. Cart <-> CartItem (One-to-Many)
        modelBuilder.Entity<CartItem>()
            .HasOne(ci => ci.Cart)
            .WithMany(c => c.CartItems)
            .HasForeignKey(ci => ci.CartId);

        // 5. CartItem <-> Product (Many-to-One)
        modelBuilder.Entity<CartItem>()
            .HasOne(ci => ci.Product)
            .WithMany()
            .HasForeignKey(ci => ci.ProductId);

        // 6. Order <-> OrderItem (One-to-Many)
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId);

        // 7. OrderItem <-> Product (Many-to-One)
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Product)
            .WithMany()
            .HasForeignKey(oi => oi.ProductId);

        // 8. Order <-> Payment (One-to-One)
        modelBuilder.Entity<Order>()
            .HasOne(o => o.Payment)
            .WithOne()
            .HasForeignKey<Payment>(p => p.OrderId);

        // Decimal Precision for currency columns
        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<OrderItem>()
            .Property(oi => oi.PriceAtPurchase)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(o => o.TotalAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Payment>()
            .Property(p => p.Amount)
            .HasPrecision(18, 2);

        // ===================== SEED DATA =====================

        // --- Categories ---
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Electronics" },
            new Category { Id = 2, Name = "Clothing" },
            new Category { Id = 3, Name = "Books" },
            new Category { Id = 4, Name = "Home & Kitchen" },
            new Category { Id = 5, Name = "Sports & Outdoors" }
        );

        // --- Products ---
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Wireless Headphones", Description = "Bluetooth over-ear headphones with noise cancellation", Price = 79.99m, Stock = 150, CategoryId = 1 },
            new Product { Id = 2, Name = "Smartphone Case", Description = "Shockproof silicone case for smartphones", Price = 14.99m, Stock = 300, CategoryId = 1 },
            new Product { Id = 3, Name = "USB-C Charger", Description = "65W fast charger with USB-C port", Price = 29.99m, Stock = 200, CategoryId = 1 },
            new Product { Id = 4, Name = "Men's T-Shirt", Description = "Cotton crew-neck t-shirt, available in multiple colors", Price = 19.99m, Stock = 500, CategoryId = 2 },
            new Product { Id = 5, Name = "Women's Running Shoes", Description = "Lightweight breathable running shoes", Price = 89.99m, Stock = 120, CategoryId = 2 },
            new Product { Id = 6, Name = "C# in Depth", Description = "Comprehensive guide to C# programming by Jon Skeet", Price = 39.99m, Stock = 80, CategoryId = 3 },
            new Product { Id = 7, Name = "Clean Code", Description = "A handbook of agile software craftsmanship by Robert C. Martin", Price = 34.99m, Stock = 60, CategoryId = 3 },
            new Product { Id = 8, Name = "Stainless Steel Water Bottle", Description = "Insulated 750ml water bottle", Price = 24.99m, Stock = 250, CategoryId = 4 },
            new Product { Id = 9, Name = "Non-Stick Frying Pan", Description = "28cm ceramic non-stick frying pan", Price = 32.99m, Stock = 100, CategoryId = 4 },
            new Product { Id = 10, Name = "Yoga Mat", Description = "6mm thick anti-slip exercise yoga mat", Price = 27.99m, Stock = 180, CategoryId = 5 }
        );

        // --- Users ---
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Username = "admin", Password = "admin123", Email = "admin@ecommerce.com", IsEmailVerified = true, Role = UserRole.Admin, Gender = UserGender.Male },
            new User { Id = 2, Username = "john_doe", Password = "john123", Email = "john@example.com", IsEmailVerified = true, Role = UserRole.User, Gender = UserGender.Male },
            new User { Id = 3, Username = "jane_smith", Password = "jane123", Email = "jane@example.com", IsEmailVerified = false, VerificationToken = "token-abc-123", Role = UserRole.User, Gender = UserGender.Female }
        );

        // --- Carts (one per user) ---
        modelBuilder.Entity<Cart>().HasData(
            new Cart { Id = 1, UserId = 1 },
            new Cart { Id = 2, UserId = 2 },
            new Cart { Id = 3, UserId = 3 }
        );

        // --- CartItems ---
        modelBuilder.Entity<CartItem>().HasData(
            new CartItem { Id = 1, CartId = 2, ProductId = 1, Quantity = 1 },  // John: Wireless Headphones
            new CartItem { Id = 2, CartId = 2, ProductId = 6, Quantity = 2 },  // John: C# in Depth x2
            new CartItem { Id = 3, CartId = 3, ProductId = 5, Quantity = 1 },  // Jane: Running Shoes
            new CartItem { Id = 4, CartId = 3, ProductId = 10, Quantity = 1 }, // Jane: Yoga Mat
            new CartItem { Id = 5, CartId = 3, ProductId = 8, Quantity = 3 }   // Jane: Water Bottle x3
        );

        // --- Orders ---
        modelBuilder.Entity<Order>().HasData(
            new Order { Id = 1, UserId = 2, OrderDate = new DateTime(2026, 1, 15), TotalAmount = 109.98m, Status = OrderStatus.Completed },
            new Order { Id = 2, UserId = 2, OrderDate = new DateTime(2026, 2, 20), TotalAmount = 29.99m, Status = OrderStatus.Completed },
            new Order { Id = 3, UserId = 3, OrderDate = new DateTime(2026, 3, 10), TotalAmount = 117.98m, Status = OrderStatus.Pending }
        );

        // --- OrderItems ---
        modelBuilder.Entity<OrderItem>().HasData(
            new OrderItem { Id = 1, OrderId = 1, ProductId = 1, Quantity = 1, PriceAtPurchase = 79.99m },  // Order 1: Headphones
            new OrderItem { Id = 2, OrderId = 1, ProductId = 2, Quantity = 2, PriceAtPurchase = 14.99m },  // Order 1: Phone Case x2
            new OrderItem { Id = 3, OrderId = 2, ProductId = 3, Quantity = 1, PriceAtPurchase = 29.99m },  // Order 2: USB-C Charger
            new OrderItem { Id = 4, OrderId = 3, ProductId = 5, Quantity = 1, PriceAtPurchase = 89.99m },  // Order 3: Running Shoes
            new OrderItem { Id = 5, OrderId = 3, ProductId = 10, Quantity = 1, PriceAtPurchase = 27.99m }, // Order 3: Yoga Mat
            new OrderItem { Id = 6, OrderId = 1, ProductId = 4, Quantity = 1, PriceAtPurchase = 19.99m }   // Order 1: T-Shirt (intentional: makes total not match for realism)
        );

        // --- Payments ---
        modelBuilder.Entity<Payment>().HasData(
            new Payment { Id = 1, OrderId = 1, Amount = 109.98m, PaymentMethod = "Credit Card", Status = PaymentStatus.Completed, PaymentDate = new DateTime(2026, 1, 15), TransactionId = "TXN-20260115-001" },
            new Payment { Id = 2, OrderId = 2, Amount = 29.99m, PaymentMethod = "PayPal", Status = PaymentStatus.Completed, PaymentDate = new DateTime(2026, 2, 20), TransactionId = "TXN-20260220-002" },
            new Payment { Id = 3, OrderId = 3, Amount = 117.98m, PaymentMethod = "Debit Card", Status = PaymentStatus.Pending, PaymentDate = new DateTime(2026, 3, 10) }
        );
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Payment> Payments { get; set; }

}
