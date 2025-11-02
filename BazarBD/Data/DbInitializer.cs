using BazarBD.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace BazarBD.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDBContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDBContext>>());

            await context.Database.MigrateAsync();

            if (context.Categories.Any())
            {
                return; // DB has been seeded
            }

            await SeedCategories(context);

            await SeedProducts(context);

        }

        private static async Task SeedCategories(ApplicationDBContext context)
        {
            var categories = new Category[]
            {
                new Category { Name = "Electronics", Description = "Electronic devices", DisplayOrder = 1, IsActive = true, CreatedDate = DateTime.Now},
                new Category { Name = "Accessories", Description = "Computer accessories", DisplayOrder = 2, IsActive = true, CreatedDate = DateTime.Now},
                new Category { Name = "Clothing", Description = "Fashion items", DisplayOrder = 3, IsActive = true, CreatedDate = DateTime.Now },
                new Category { Name = "Books", Description = "Educational books", DisplayOrder = 4, IsActive = true, CreatedDate = DateTime.Now },
                new Category { Name = "Home & Kitchen", Description = "Home appliances", DisplayOrder = 5, IsActive = true, CreatedDate = DateTime.Now }
            };
            context.Categories.AddRange(categories);
            await context.SaveChangesAsync();
        }

        private static async Task SeedProducts(ApplicationDBContext context)
        {
            var products = new Product[]
            {
                // Electronics Category (CategoryId = 1)
                new Product
                {
                    Name = "Dell XPS 15 Laptop",
                    Description = "High performance laptop with Intel i7, 16GB RAM, 512GB SSD, 15.6 inch 4K display",
                    Price = 125000,
                    CategoryId = 1,
                    Stock = 15,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "MacBook Pro 14",
                    Description = "Apple M2 Pro chip, 16GB unified memory, 512GB SSD, stunning Retina display",
                    Price = 245000,
                    CategoryId = 1,
                    Stock = 8,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "iPhone 15 Pro",
                    Description = "Latest iPhone with A17 Pro chip, 256GB storage, titanium design, 48MP camera",
                    Price = 145000,
                    CategoryId = 1,
                    Stock = 30,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Samsung Galaxy S24 Ultra",
                    Description = "Flagship Android phone with 200MP camera, S Pen, 12GB RAM, 512GB storage",
                    Price = 135000,
                    CategoryId = 1,
                    Stock = 25,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "iPad Pro 12.9",
                    Description = "M2 chip, 11-inch Liquid Retina display, 128GB, Apple Pencil support",
                    Price = 95000,
                    CategoryId = 1,
                    Stock = 20,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Sony WH-1000XM5",
                    Description = "Industry-leading noise cancellation, 30-hour battery, premium sound quality",
                    Price = 35000,
                    CategoryId = 1,
                    Stock = 40,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "LG 55\" 4K OLED TV",
                    Description = "OLED display, 4K resolution, HDR10, Dolby Vision, smart TV features",
                    Price = 185000,
                    CategoryId = 1,
                    Stock = 12,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Canon EOS R6 Camera",
                    Description = "Full-frame mirrorless camera, 20MP sensor, 4K video, in-body stabilization",
                    Price = 285000,
                    CategoryId = 1,
                    Stock = 6,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },

                // Accessories Category (CategoryId = 2)
                new Product
                {
                    Name = "Logitech MX Master 3S",
                    Description = "Ergonomic wireless mouse with MagSpeed scrolling and precise tracking",
                    Price = 8500,
                    CategoryId = 2,
                    Stock = 50,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Keychron K8 Mechanical Keyboard",
                    Description = "Wireless mechanical keyboard, hot-swappable switches, RGB backlight",
                    Price = 12500,
                    CategoryId = 2,
                    Stock = 35,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Anker PowerCore 20000mAh",
                    Description = "High-capacity portable charger with fast charging, dual USB ports",
                    Price = 4500,
                    CategoryId = 2,
                    Stock = 80,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "SanDisk 1TB SSD External",
                    Description = "Portable SSD with 1050MB/s read speed, USB-C, compact design",
                    Price = 15000,
                    CategoryId = 2,
                    Stock = 45,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Apple AirPods Pro 2",
                    Description = "Active noise cancellation, adaptive transparency, personalized spatial audio",
                    Price = 28000,
                    CategoryId = 2,
                    Stock = 60,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Belkin USB-C Hub 7-in-1",
                    Description = "Multi-port adapter with HDMI, USB 3.0, SD card reader, ethernet",
                    Price = 6500,
                    CategoryId = 2,
                    Stock = 55,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Webcam Logitech C920",
                    Description = "Full HD 1080p webcam with autofocus and stereo audio",
                    Price = 9500,
                    CategoryId = 2,
                    Stock = 40,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Phone Case iPhone 15",
                    Description = "Silicone protective case with MagSafe compatibility, multiple colors",
                    Price = 1800,
                    CategoryId = 2,
                    Stock = 150,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },

                // Clothing Category (CategoryId = 3)
                new Product
                {
                    Name = "Premium Cotton T-Shirt",
                    Description = "100% organic cotton, comfortable fit, available in multiple colors",
                    Price = 1200,
                    CategoryId = 3,
                    Stock = 100,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Levi's 501 Original Jeans",
                    Description = "Classic straight fit jeans, durable denim, button fly",
                    Price = 6500,
                    CategoryId = 3,
                    Stock = 75,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Nike Air Zoom Pegasus",
                    Description = "Running shoes with responsive cushioning, breathable mesh upper",
                    Price = 12500,
                    CategoryId = 3,
                    Stock = 60,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Adidas Track Jacket",
                    Description = "Classic sporty jacket with iconic three stripes, full zip",
                    Price = 5500,
                    CategoryId = 3,
                    Stock = 45,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Formal Dress Shirt",
                    Description = "Business professional shirt, wrinkle-free fabric, slim fit",
                    Price = 2800,
                    CategoryId = 3,
                    Stock = 90,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Winter Wool Coat",
                    Description = "Elegant wool blend coat, warm lining, classic design",
                    Price = 15000,
                    CategoryId = 3,
                    Stock = 25,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Summer Dress",
                    Description = "Floral print cotton dress, comfortable for warm weather",
                    Price = 3500,
                    CategoryId = 3,
                    Stock = 70,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Sports Shorts",
                    Description = "Quick-dry athletic shorts with pockets, elastic waistband",
                    Price = 1800,
                    CategoryId = 3,
                    Stock = 85,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },

                // Books Category (CategoryId = 4)
                new Product
                {
                    Name = "Clean Code by Robert Martin",
                    Description = "A handbook of agile software craftsmanship, essential for developers",
                    Price = 2500,
                    CategoryId = 4,
                    Stock = 40,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Design Patterns by Gang of Four",
                    Description = "Elements of reusable object-oriented software, classic programming book",
                    Price = 3200,
                    CategoryId = 4,
                    Stock = 35,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Atomic Habits by James Clear",
                    Description = "Proven strategies for building good habits and breaking bad ones",
                    Price = 1800,
                    CategoryId = 4,
                    Stock = 80,
                    CreatedDate = DateTime.Today    ,
                    IsActive = true
                },
                new Product
                {
                    Name = "The Pragmatic Programmer",
                    Description = "Your journey to mastery, essential for software developers",
                    Price = 2800,
                    CategoryId = 4,
                    Stock = 45,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Harry Potter Complete Set",
                    Description = "All 7 books in the magical series by J.K. Rowling",
                    Price = 8500,
                    CategoryId = 4,
                    Stock = 20,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Thinking, Fast and Slow",
                    Description = "Daniel Kahneman's exploration of human thinking patterns",
                    Price = 2200,
                    CategoryId = 4,
                    Stock = 55,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Python Crash Course",
                    Description = "Hands-on introduction to programming with Python",
                    Price = 2600,
                    CategoryId = 4,
                    Stock = 60,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "The Lean Startup",
                    Description = "How today's entrepreneurs build successful businesses",
                    Price = 1900,
                    CategoryId = 4,
                    Stock = 50,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },

                // Home & Kitchen Category (CategoryId = 5)
                new Product
                {
                    Name = "Instant Pot Duo 7-in-1",
                    Description = "Multi-functional pressure cooker, slow cooker, rice cooker",
                    Price = 15500,
                    CategoryId = 5,
                    Stock = 30,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Ninja Air Fryer",
                    Description = "6-quart air fryer with crisp technology, oil-free cooking",
                    Price = 18000,
                    CategoryId = 5,
                    Stock = 25,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "KitchenAid Stand Mixer",
                    Description = "Classic stand mixer with 10 speeds, 5-quart bowl",
                    Price = 35000,
                    CategoryId = 5,
                    Stock = 15,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Dyson V11 Vacuum Cleaner",
                    Description = "Cordless vacuum with powerful suction, 60-minute runtime",
                    Price = 55000,
                    CategoryId = 5,
                    Stock = 18,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Nespresso Coffee Machine",
                    Description = "Espresso maker with milk frother, 19-bar pressure",
                    Price = 28000,
                    CategoryId = 5,
                    Stock = 22,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Ceramic Dinnerware Set",
                    Description = "16-piece dinner set, microwave and dishwasher safe",
                    Price = 6500,
                    CategoryId = 5,
                    Stock = 40,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Stainless Steel Cookware Set",
                    Description = "10-piece professional cookware set with glass lids",
                    Price = 22000,
                    CategoryId = 5,
                    Stock = 28,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Smart LED Bulbs 4-Pack",
                    Description = "Wi-Fi enabled color-changing bulbs, voice control compatible",
                    Price = 4500,
                    CategoryId = 5,
                    Stock = 70,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Memory Foam Pillow Set",
                    Description = "2-pack ergonomic pillows with cooling gel, hypoallergenic",
                    Price = 5500,
                    CategoryId = 5,
                    Stock = 50,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                },
                new Product
                {
                    Name = "Robot Vacuum Cleaner",
                    Description = "Self-charging robot vacuum with app control, smart navigation",
                    Price = 32000,
                    CategoryId = 5,
                    Stock = 12,
                    CreatedDate = DateTime.Today,
                    IsActive = true
                }
            };


            context.Products.AddRange(products);
            await context.SaveChangesAsync();
        }
    }
}