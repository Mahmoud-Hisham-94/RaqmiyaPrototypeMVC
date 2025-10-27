using Bogus;
using ITI_Raqmiya_MVC.Data;
using ITI_Raqmiya_MVC.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text;

namespace ITI_Raqmiya_MVC.Data
{
    public static class SeedData
    {
        public static async Task SeedAsync(RaqmiyaContext context)
        {
            // Check if data already exists
            if (context.Users.Any())
            {
                return; // Database has been seeded
            }

            // Seed Users
            var users = GenerateUsers(10);
            context.Users.AddRange(users);
            await context.SaveChangesAsync();

            // Seed Categories
            var categories = GenerateCategories();
            context.Categories.AddRange(categories);
            await context.SaveChangesAsync();

            // Seed Tags
            var tags = GenerateTags();
            context.Tags.AddRange(tags);
            await context.SaveChangesAsync();

            // Seed Products
            var products = GenerateProducts(users, categories, tags);
            context.Products.AddRange(products);
            await context.SaveChangesAsync();

            // Seed Reviews
            var reviews = GenerateReviews(products, users);
            context.Reviews.AddRange(reviews);
            await context.SaveChangesAsync();
        }

        private static List<User> GenerateUsers(int count)
        {
            var users = new List<User>();
            var faker = new Faker();
            var password = "Password123!";

            for (int i = 0; i < count; i++)
            {
                var salt = GenerateSalt();
                var user = new User
                {
                    Username = faker.Internet.UserName(),
                    Email = faker.Internet.Email(),
                    PasswordHash = HashPassword(password, salt),
                    Salt = salt,
                    CreatedAt = faker.Date.Past(1),
                    IsCreator = faker.Random.Bool(0.7f), // 70% chance of being a creator
                    ProfileDescription = faker.Lorem.Sentence(),
                    ProfileImageUrl = faker.Image.PlaceholderUrl(200, 200)
                };
                
                users.Add(user);
            }

            return users;
        }

        private static List<Category> GenerateCategories()
        {
            var categories = new List<Category>
            {
                new Category { Name = "Digital Art", Description = "Beautiful digital artwork and illustrations" },
                new Category { Name = "Photography", Description = "Stunning photographs and images" },
                new Category { Name = "Courses", Description = "Educational courses and tutorials" },
                new Category { Name = "Templates", Description = "Professional templates and designs" },
                new Category { Name = "3D Models", Description = "3D models and assets" },
                new Category { Name = "Audio", Description = "Music, sound effects, and audio tracks" }
            };

            return categories;
        }

        private static List<Tag> GenerateTags()
        {
            var tags = new List<Tag>
            {
                new Tag { Name = "premium" },
                new Tag { Name = "free" },
                new Tag { Name = "new" },
                new Tag { Name = "trending" },
                new Tag { Name = "featured" },
                new Tag { Name = "beginner-friendly" },
                new Tag { Name = "advanced" },
                new Tag { Name = "vintage" },
                new Tag { Name = "modern" },
                new Tag { Name = "abstract" }
            };

            return tags;
        }

        private static List<Product> GenerateProducts(List<User> users, List<Category> categories, List<Tag> tags)
        {
            var products = new List<Product>();
            var creators = users.Where(u => u.IsCreator).ToList();
            var productTypes = new[] { "digital_download", "subscription", "course" };
            var currencies = new[] { "USD", "EUR", "GBP", "EGP" };

            var baseFaker = new Faker();
            var faker = new Faker<Product>()
                .RuleFor(p => p.Name, f => f.Commerce.ProductName())
                .RuleFor(p => p.Description, f => f.Lorem.Paragraph())
                .RuleFor(p => p.Price, f => Math.Round(f.Random.Decimal(5, 200), 2))
                .RuleFor(p => p.Currency, f => f.PickRandom(currencies))
                .RuleFor(p => p.ProductType, f => f.PickRandom(productTypes))
                .RuleFor(p => p.CoverImageUrl, f => f.PickRandom(new[]
                {
                    "https://images.unsplash.com/photo-1517077304055-6e89abbf09b0?w=400",
                    "https://images.unsplash.com/photo-1498050108023-c5249f4df085?w=400",
                    "https://images.unsplash.com/photo-1451187580459-43490279c0fa?w=400",
                    "https://images.unsplash.com/photo-1550745165-9bc0b252726f?w=400",
                    "https://images.unsplash.com/photo-1506905925346-21bda4d32df4?w=400",
                    "https://images.unsplash.com/photo-1481627834876-b7833e8f5570?w=400",
                    "https://images.unsplash.com/photo-1551288049-bebda4e38f71?w=400",
                    "https://images.unsplash.com/photo-1542744173-8e7e53415bb0?w=400",
                    "https://images.unsplash.com/photo-1497366216548-37526070297c?w=400",
                    "https://images.unsplash.com/photo-1504868584819-f8e8b4b6d7e3?w=400"
                }))
                .RuleFor(p => p.IsPublic, f => f.Random.Bool(0.8f)) // 80% chance of being public
                .RuleFor(p => p.Permalink, (f, p) => GeneratePermalink(p.Name))
                .RuleFor(p => p.Status, f => "published")
                .RuleFor(p => p.PublishedAt, f => f.Date.Recent(30))
                .RuleFor(p => p.CreatorId, f => f.PickRandom(creators).Id);

            for (int i = 0; i < 30; i++)
            {
                var product = faker.Generate();
                
                // Assign random categories
                var categoryIds = categories.Take(baseFaker.Random.Int(1, 3))
                    .Select(c => c.Id)
                    .ToList();
                product.ProductCategories = categoryIds.Select(catId => new ProductCategory
                {
                    ProductId = product.Id,
                    CategoryId = catId
                }).ToList();

                // Assign random tags
                var tagIds = tags.Take(baseFaker.Random.Int(2, 5))
                    .Select(t => t.Id)
                    .ToList();
                product.ProductTags = tagIds.Select(tagId => new ProductTag
                {
                    ProductId = product.Id,
                    TagId = tagId
                }).ToList();

                products.Add(product);
            }

            return products;
        }

        private static List<Review> GenerateReviews(List<Product> products, List<User> users)
        {
            var reviews = new List<Review>();
            var faker = new Faker();
            var reviewFaker = new Faker<Review>()
                .RuleFor(r => r.Rating, f => f.Random.Int(1, 5))
                .RuleFor(r => r.Comment, f => f.Lorem.Sentence())
                .RuleFor(r => r.CreatedAt, f => f.Date.Recent(60))
                .RuleFor(r => r.IsApproved, f => true);

            foreach (var product in products.Where(p => p.IsPublic))
            {
                // Add 0-5 reviews per product
                var reviewCount = faker.Random.Int(0, 5);
                for (int i = 0; i < reviewCount; i++)
                {
                    var review = reviewFaker.Generate();
                    review.ProductId = product.Id;
                    review.UserId = faker.PickRandom(users).Id;
                    reviews.Add(review);
                }
            }

            return reviews;
        }

        private static string GeneratePermalink(string productName)
        {
            var permalink = productName
                .ToLowerInvariant()
                .Replace(" ", "-")
                .Replace("'", "")
                .Replace(".", "")
                .Replace(",", "")
                .Replace("!", "")
                .Replace("?", "");
            
            // Ensure it's unique by adding timestamp
            return $"{permalink}-{DateTime.UtcNow.Ticks}";
        }

        private static string HashPassword(string password, string salt)
        {
            using (var sha256 = SHA256.Create())
            {
                var combinedBytes = Encoding.UTF8.GetBytes(salt + password);
                var hashedBytes = sha256.ComputeHash(combinedBytes);
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private static string GenerateSalt()
        {
            var saltBytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }
    }
}
