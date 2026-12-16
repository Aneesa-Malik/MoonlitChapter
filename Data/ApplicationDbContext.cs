using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MoonlitChapter.Models;

namespace MoonlitChapter.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Address> Addresses => Set<Address>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Author> Authors => Set<Author>();
        public DbSet<Book> Books => Set<Book>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Review> Reviews => Set<Review>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Order>()
                .HasOne(o => o.ShippingAddress)
                .WithMany()
                .HasForeignKey(o => o.ShippingAddressId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "English Novels", Description = "Classic and modern English literature." },
                new Category { Id = 2, Name = "Urdu Novels", Description = "Celebrated Urdu novels and fiction." }
            );

            builder.Entity<Author>().HasData(
                new Author { Id = 1, Name = "Jane Austen", Language = "English", Bio = "Iconic English novelist known for timeless classics of wit, romance, and society." },
                new Author { Id = 2, Name = "Charles Dickens", Language = "English", Bio = "Celebrated Victorian author of unforgettable characters and social classics." },
                new Author { Id = 3, Name = "George Orwell", Language = "English", Bio = "Renowned English novelist and essayist famous for Animal Farm and 1984." },
                new Author { Id = 4, Name = "Agatha Christie", Language = "English", Bio = "The Queen of Mystery, bestselling author of Hercule Poirot and Miss Marple." },
                new Author { Id = 5, Name = "Umera Ahmed", Language = "Urdu", Bio = "Acclaimed Urdu novelist renowned for spiritual and emotionally moving stories." },
                new Author { Id = 6, Name = "Nemrah Ahmed", Language = "Urdu", Bio = "Bestselling Urdu fiction writer celebrated for gripping plots and mystery." },
                new Author { Id = 7, Name = "Sumaira Hameed", Language = "Urdu", Bio = "Beloved Urdu storyteller known for soulful, poetic, and heartwarming novels." },
                new Author { Id = 8, Name = "Noor Rajpoot", Language = "Urdu", Bio = "Popular contemporary Urdu novelist famous for inspiring and emotional narratives." },
                new Author { Id = 9, Name = "Mehr-un-Nisa Shahmeer", Language = "Urdu", Bio = "Modern Urdu fiction writer celebrated for intense romance and memorable characters." }
            );

            builder.Entity<Book>().HasData(
                // === 1. JANE AUSTEN ===
                new Book { Id = 1, Title = "Pride and Prejudice", Author = "Jane Austen", AuthorId = 1, CategoryId = 1, Price = 1450, StockQuantity = 30, IsFeatured = true, ImageUrl = "/images/Pride and Prejudice.jpeg", Description = "Elizabeth Bennet and Mr. Darcy navigate pride, prejudice, and timeless romance in Regency society." },
                new Book { Id = 2, Title = "Sense and Sensibility", Author = "Jane Austen", AuthorId = 1, CategoryId = 1, Price = 1400, StockQuantity = 25, IsFeatured = false, ImageUrl = "/images/Sense and Sensibility.jpeg", Description = "The Dashwood sisters balance reason and emotion while facing love, heartbreak, and social expectations." },
                new Book { Id = 3, Title = "Emma", Author = "Jane Austen", AuthorId = 1, CategoryId = 1, Price = 1500, StockQuantity = 22, IsFeatured = false, ImageUrl = "/images/Emma.jpeg", Description = "A witty comedy of manners following young Emma Woodhouse and her well-meaning matchmaking schemes." },
                new Book { Id = 4, Title = "Persuasion", Author = "Jane Austen", AuthorId = 1, CategoryId = 1, Price = 1350, StockQuantity = 20, IsFeatured = false, ImageUrl = "/images/Persuasion.jpeg", Description = "Anne Elliot gets a second chance at true love eight years after being persuaded to give up Captain Wentworth." },
                new Book { Id = 5, Title = "Mansfield Park", Author = "Jane Austen", AuthorId = 1, CategoryId = 1, Price = 1480, StockQuantity = 18, IsFeatured = false, ImageUrl = "/images/MansField.jpeg", Description = "Quiet and principled Fanny Price grows up among her wealthy relatives and stays true to her conscience." },
                new Book { Id = 6, Title = "Northanger Abbey", Author = "Jane Austen", AuthorId = 1, CategoryId = 1, Price = 1300, StockQuantity = 24, IsFeatured = false, ImageUrl = "/images/Northanger.jpeg", Description = "Catherine Morland's imagination runs wild with Gothic mystery during her stay at Northanger Abbey." },
                new Book { Id = 7, Title = "Lady Susan", Author = "Jane Austen", AuthorId = 1, CategoryId = 1, Price = 1250, StockQuantity = 19, IsFeatured = false, ImageUrl = "/images/Lady Susan.jpeg", Description = "A sharp epistolary novella centered on the charming, clever, and manipulative Lady Susan Vernon." },
                new Book { Id = 8, Title = "Sanditon", Author = "Jane Austen", AuthorId = 1, CategoryId = 1, Price = 1280, StockQuantity = 16, IsFeatured = false, ImageUrl = "/images/Sandition.jpeg", Description = "Jane Austen's lively unfinished seaside novel filled with eccentric guests and budding romance." },
                new Book { Id = 9, Title = "The Watsons", Author = "Jane Austen", AuthorId = 1, CategoryId = 1, Price = 1200, StockQuantity = 15, IsFeatured = false, ImageUrl = "/images/The Watsons.jpeg", Description = "Emma Watson returns to her modest family home and navigates marriage prospects and provincial society." },
                new Book { Id = 10, Title = "Love and Friendship", Author = "Jane Austen", AuthorId = 1, CategoryId = 1, Price = 1180, StockQuantity = 21, IsFeatured = false, ImageUrl = "/images/Love and Friendship.jpeg", Description = "A sparkling, humorous collection of early letters satirizing dramatic romance and sensibility." },

                // === 2. CHARLES DICKENS ===
                new Book { Id = 11, Title = "Oliver Twist", Author = "Charles Dickens", AuthorId = 2, CategoryId = 1, Price = 1550, StockQuantity = 28, IsFeatured = true, ImageUrl = "/images/Liver Time.jpeg", Description = "The unforgettable journey of young orphan Oliver Twist surviving the dark streets of Victorian London." },
                new Book { Id = 12, Title = "Great Expectations", Author = "Charles Dickens", AuthorId = 2, CategoryId = 1, Price = 1650, StockQuantity = 25, IsFeatured = false, ImageUrl = "/images/Great Expectations.jpeg", Description = "Pip rises from humble beginnings to wealth while discovering the true meaning of loyalty and love." },
                new Book { Id = 13, Title = "David Copperfield", Author = "Charles Dickens", AuthorId = 2, CategoryId = 1, Price = 1750, StockQuantity = 22, IsFeatured = false, ImageUrl = "/images/David Copperfield.jpeg", Description = "A deeply personal coming-of-age masterpiece tracing David's hardships, friendships, and literary triumph." },
                new Book { Id = 14, Title = "A Tale of Two Cities", Author = "Charles Dickens", AuthorId = 2, CategoryId = 1, Price = 1600, StockQuantity = 26, IsFeatured = false, ImageUrl = "/images/A Tale of Two Citites.jpeg", Description = "A sweeping story of love, resurrection, and sacrifice set in London and Paris during the French Revolution." },
                new Book { Id = 15, Title = "Bleak House", Author = "Charles Dickens", AuthorId = 2, CategoryId = 1, Price = 1700, StockQuantity = 18, IsFeatured = false, ImageUrl = "/images/Bleak House.jpeg", Description = "A gripping legal mystery and social portrait centered around the endless Jarndyce and Jarndyce lawsuit." },
                new Book { Id = 16, Title = "Hard Times", Author = "Charles Dickens", AuthorId = 2, CategoryId = 1, Price = 1400, StockQuantity = 24, IsFeatured = false, ImageUrl = "/images/Hard Time.jpeg", Description = "A powerful critique of industrial society where cold facts clash with imagination and human compassion." },
                new Book { Id = 17, Title = "Nicholas Nickleby", Author = "Charles Dickens", AuthorId = 2, CategoryId = 1, Price = 1680, StockQuantity = 19, IsFeatured = false, ImageUrl = "/images/Nicholas.jpeg", Description = "Young Nicholas fights to protect his family from cruelty and greed across nineteenth-century England." },
                new Book { Id = 18, Title = "Little Dorrit", Author = "Charles Dickens", AuthorId = 2, CategoryId = 1, Price = 1620, StockQuantity = 17, IsFeatured = false, ImageUrl = "/images/Little Dorrit.jpeg", Description = "Amy Dorrit cares for her imprisoned father in Marshalsea while unexpected fortune changes their fate." },
                new Book { Id = 19, Title = "Our Mutual Friend", Author = "Charles Dickens", AuthorId = 2, CategoryId = 1, Price = 1720, StockQuantity = 16, IsFeatured = false, ImageUrl = "/images/Our Mutual Friend.jpeg", Description = "A richly woven tale of hidden identities, wealth, and redemption along the River Thames." },
                new Book { Id = 20, Title = "The Pickwick Papers", Author = "Charles Dickens", AuthorId = 2, CategoryId = 1, Price = 1580, StockQuantity = 20, IsFeatured = false, ImageUrl = "/images/The Pickwick Papers.jpeg", Description = "The hilarious and heartwarming adventures of Samuel Pickwick and his eccentric traveling companions." },
// === 3. GEORGE ORWELL ===
new Book { Id = 21, Title = "Animal Farm", Author = "George Orwell", AuthorId = 3, CategoryId = 1, Price = 1250, StockQuantity = 35, IsFeatured = true, ImageUrl = "/images/Animal Farm.jpeg", Description = "A timeless allegorical fable where farm animals rebel in search of equality, only to face a new tyranny." },
new Book { Id = 22, Title = "Nineteen Eighty-Four", Author = "George Orwell", AuthorId = 3, CategoryId = 1, Price = 1500, StockQuantity = 30, IsFeatured = false, ImageUrl = "/images/1984.jpeg", Description = "Winston Smith struggles for truth, memory, and personal freedom under the watchful eye of Big Brother." },
new Book { Id = 23, Title = "Burmese Days", Author = "George Orwell", AuthorId = 3, CategoryId = 1, Price = 1420, StockQuantity = 20, IsFeatured = false, ImageUrl = "/images/Burmese Days.jpeg", Description = "A gripping novel set in colonial Burma exploring moral conflict, isolation, and imperial power." },
new Book { Id = 24, Title = "A Clergyman's Daughter", Author = "George Orwell", AuthorId = 3, CategoryId = 1, Price = 1380, StockQuantity = 18, IsFeatured = false, ImageUrl = "/images/A Clergymans Daughter.jpeg", Description = "Dorothy Hare loses her memory and experiences poverty, resilience, and self-discovery across England." },
new Book { Id = 25, Title = "Keep the Aspidistra Flying", Author = "George Orwell", AuthorId = 3, CategoryId = 1, Price = 1400, StockQuantity = 22, IsFeatured = false, ImageUrl = "/images/Keep The Aspidistra Flying.jpeg", Description = "A young poet rejects the worship of money in 1930s London, testing his ideals against everyday reality." },
new Book { Id = 26, Title = "Coming Up for Air", Author = "George Orwell", AuthorId = 3, CategoryId = 1, Price = 1390, StockQuantity = 19, IsFeatured = false, ImageUrl = "/images/Coming Up for Air.jpeg", Description = "George Bowling returns to his childhood village seeking peace before the shadow of World War II." },
new Book { Id = 27, Title = "Down and Out in Paris and London", Author = "George Orwell", AuthorId = 3, CategoryId = 1, Price = 1450, StockQuantity = 24, IsFeatured = false, ImageUrl = "/images/Down and Out  in Paris and London .jpeg", Description = "An eye-opening memoir of survival, hardship, and human dignity among the working poor in two great cities." },
new Book { Id = 28, Title = "Homage to Catalonia", Author = "George Orwell", AuthorId = 3, CategoryId = 1, Price = 1480, StockQuantity = 17, IsFeatured = false, ImageUrl = "/images/Homage to Catatlonia.jpeg", Description = "Orwell's firsthand account of courage, camaraderie, and political intrigue during the Spanish Civil War." },
new Book { Id = 29, Title = "The Road to Wigan Pier", Author = "George Orwell", AuthorId = 3, CategoryId = 1, Price = 1440, StockQuantity = 21, IsFeatured = false, ImageUrl = "/images/The Road To Wigan Pier.jpeg", Description = "A powerful investigation into working-class life, industrial hardship, and social justice in northern England." },
new Book { Id = 30, Title = "Why I Write", Author = "George Orwell", AuthorId = 3, CategoryId = 1, Price = 1150, StockQuantity = 26, IsFeatured = false, ImageUrl = "/images/Why I Write.jpeg", Description = "Orwell's celebrated essays reflecting on honesty, political purpose, and the craft of clear writing." },
// === 4. AGATHA CHRISTIE ===
new Book { Id = 31, Title = "Murder on the Orient Express", Author = "Agatha Christie", AuthorId = 4, CategoryId = 1, Price = 1550, StockQuantity = 30, IsFeatured = true, ImageUrl = "/images/Murder On The ORIENT ExPress.jpeg", Description = "Detective Hercule Poirot investigates a baffling murder aboard a luxurious snowbound train." },
new Book { Id = 32, Title = "And Then There Were None", Author = "Agatha Christie", AuthorId = 4, CategoryId = 1, Price = 1600, StockQuantity = 28, IsFeatured = false, ImageUrl = "/images/And Then There Were None.jpeg", Description = "Ten strangers invited to a secluded island face a chilling mystery as they disappear one by one." },
new Book { Id = 33, Title = "The Murder of Roger Ackroyd", Author = "Agatha Christie", AuthorId = 4, CategoryId = 1, Price = 1500, StockQuantity = 25, IsFeatured = false, ImageUrl = "/images/The Murder of Roger Ackroyd.jpeg", Description = "Hercule Poirot comes out of retirement in a quiet English village to solve a murder with a legendary twist." },
new Book { Id = 34, Title = "Death on the Nile", Author = "Agatha Christie", AuthorId = 4, CategoryId = 1, Price = 1580, StockQuantity = 24, IsFeatured = false, ImageUrl = "/images/Death OnThe Nile.jpeg", Description = "A glamorous cruise down the Nile turns deadly, leaving Hercule Poirot to uncover hidden motives." },
new Book { Id = 35, Title = "The ABC Murders", Author = "Agatha Christie", AuthorId = 4, CategoryId = 1, Price = 1480, StockQuantity = 22, IsFeatured = false, ImageUrl = "/images/ABC Murder.jpeg", Description = "A cunning serial killer taunts Hercule Poirot with alphabetical clues across England." },
new Book { Id = 36, Title = "The Mysterious Affair at Styles", Author = "Agatha Christie", AuthorId = 4, CategoryId = 1, Price = 1450, StockQuantity = 20, IsFeatured = false, ImageUrl = "/images/The Mysterious Affair At Styles .jpeg", Description = "Hercule Poirot's very first case solves a shocking poisoning at an English country manor." },
new Book { Id = 37, Title = "The Body in the Library", Author = "Agatha Christie", AuthorId = 4, CategoryId = 1, Price = 1490, StockQuantity = 21, IsFeatured = false, ImageUrl = "/images/The Body In the Library.jpeg", Description = "Miss Marple uses her sharp intuition to solve the mystery of an unknown young woman found in a quiet study." },
new Book { Id = 38, Title = "Evil Under the Sun", Author = "Agatha Christie", AuthorId = 4, CategoryId = 1, Price = 1520, StockQuantity = 19, IsFeatured = false, ImageUrl = "/images/Evil Under The Sun.jpeg", Description = "Hercule Poirot's peaceful seaside holiday is interrupted when a glamorous actress is murdered on the beach." },
new Book { Id = 39, Title = "Five Little Pigs", Author = "Agatha Christie", AuthorId = 4, CategoryId = 1, Price = 1540, StockQuantity = 23, IsFeatured = false, ImageUrl = "/images/Five Little Pigs.jpeg", Description = "Sixteen years after a famous painter's death, Hercule Poirot reconstructs the past through five witnesses." },
new Book { Id = 40, Title = "Peril at End House", Author = "Agatha Christie", AuthorId = 4, CategoryId = 1, Price = 1470, StockQuantity = 20, IsFeatured = false, ImageUrl = "/images/Peril At End House.jpeg", Description = "Hercule Poirot races against time to protect a young heiress from a series of mysterious near-fatal accidents." },
// === 5. UMERA AHMED ===
new Book { Id = 41, Title = "Peer-e-Kamil", Author = "Umera Ahmed", AuthorId = 5, CategoryId = 2, Price = 1650, StockQuantity = 30, IsFeatured = true, ImageUrl = "/images/Peer-e-Kamil.jpeg", Description = "An inspiring spiritual journey exploring faith, purpose, and transformation." },
new Book { Id = 42, Title = "Aab-e-Hayat", Author = "Umera Ahmed", AuthorId = 5, CategoryId = 2, Price = 1900, StockQuantity = 25, IsFeatured = false, ImageUrl = "/images/Aab-e-Hayat.jpeg", Description = "The acclaimed sequel continuing the journey of Salar Sikandar and Imama Hashim." },
new Book { Id = 43, Title = "Alif", Author = "Umera Ahmed", AuthorId = 5, CategoryId = 2, Price = 1750, StockQuantity = 28, IsFeatured = false, ImageUrl = "/images/Alif.jpeg", Description = "A soulful tale of art, spirituality, and rediscovering one's true purpose." },
new Book { Id = 44, Title = "Zindagi Gulzar Hai", Author = "Umera Ahmed", AuthorId = 5, CategoryId = 2, Price = 1600, StockQuantity = 26, IsFeatured = false, ImageUrl = "/images/Zindagi Gulzar Hai.jpeg", Description = "The beloved story of Kashaf and Zaroon navigating pride, family, and love." },
new Book { Id = 45, Title = "Shehr-e-Zaat", Author = "Umera Ahmed", AuthorId = 5, CategoryId = 2, Price = 1450, StockQuantity = 22, IsFeatured = false, ImageUrl = "/images/Sher -e-Zaat.jpeg", Description = "Falak's journey from worldly glamour to spiritual awakening and self-realization." },
new Book { Id = 46, Title = "Man-o-Salwa", Author = "Umera Ahmed", AuthorId = 5, CategoryId = 2, Price = 1700, StockQuantity = 20, IsFeatured = false, ImageUrl = "/images/Man-o-Salwa.jpeg", Description = "A moving story exploring dreams, desires, and the true meaning of blessings." },
new Book { Id = 47, Title = "La Hasil", Author = "Umera Ahmed", AuthorId = 5, CategoryId = 2, Price = 1550, StockQuantity = 21, IsFeatured = false, ImageUrl = "/images/La Hasil.jpeg", Description = "A poignant narrative about relationships, sacrifice, and life's unforeseen turns." },
new Book { Id = 48, Title = "Meri Zaat Zarra-e-Benishan", Author = "Umera Ahmed", AuthorId = 5, CategoryId = 2, Price = 1500, StockQuantity = 24, IsFeatured = false, ImageUrl = "/images/Meri Zaat Zarra -e-Benishan.jpeg", Description = "A deeply emotional story of patience, silence, and truth prevailing over injustice." },
new Book { Id = 49, Title = "Aks", Author = "Umera Ahmed", AuthorId = 5, CategoryId = 2, Price = 1680, StockQuantity = 19, IsFeatured = false, ImageUrl = "/images/Aks.jpeg", Description = "A psychological and emotional tale of healing from past trauma and finding peace." },
new Book { Id = 50, Title = "Dana Pani", Author = "Umera Ahmed", AuthorId = 5, CategoryId = 2, Price = 1480, StockQuantity = 18, IsFeatured = false, ImageUrl = "/images/Dana Paani.jpeg", Description = "A compelling collection reflecting human destiny, choices, and resilience." },
// === 6. NEMRAH AHMED ===
new Book { Id = 51, Title = "Jannat Kay Pattay", Author = "Nemrah Ahmed", AuthorId = 6, CategoryId = 2, Price = 1800, StockQuantity = 30, IsFeatured = true, ImageUrl = "/images/Jannat k Pattay.jpeg", Description = "Haya Suleman's unforgettable journey of courage, faith, and resilience in Istanbul." },
new Book { Id = 52, Title = "Namal", Author = "Nemrah Ahmed", AuthorId = 6, CategoryId = 2, Price = 2200, StockQuantity = 25, IsFeatured = false, ImageUrl = "/images/Namal.jpeg", Description = "A gripping masterpiece of mystery, justice, and family loyalty." },
new Book { Id = 53, Title = "Mushaf", Author = "Nemrah Ahmed", AuthorId = 6, CategoryId = 2, Price = 1650, StockQuantity = 27, IsFeatured = false, ImageUrl = "/images/Mushaf.jpeg", Description = "Mehmal's life transforms as she discovers guidance and strength through the Quran." },
new Book { Id = 54, Title = "Haalim", Author = "Nemrah Ahmed", AuthorId = 6, CategoryId = 2, Price = 2100, StockQuantity = 22, IsFeatured = false, ImageUrl = "/images/Haalim.jpeg", Description = "A thrilling time-travel mystery blending ambition, secrets, and destiny." },
new Book { Id = 55, Title = "Maala", Author = "Nemrah Ahmed", AuthorId = 6, CategoryId = 2, Price = 1950, StockQuantity = 24, IsFeatured = false, ImageUrl = "/images/Maala.jpeg", Description = "A captivating story of patience, hope, and overcoming life's hardest trials." },
new Book { Id = 56, Title = "Karakoram Ka Taj Mahal", Author = "Nemrah Ahmed", AuthorId = 6, CategoryId = 2, Price = 1550, StockQuantity = 20, IsFeatured = false, ImageUrl = "/images/Karakoram Ka Taj Mahal.jpeg", Description = "An adventurous and emotional tale set against the majestic mountains of Pakistan." },
new Book { Id = 57, Title = "Paras", Author = "Nemrah Ahmed", AuthorId = 6, CategoryId = 2, Price = 1450, StockQuantity = 19, IsFeatured = false, ImageUrl = "/images/Paras.jpeg", Description = "A touching story about self-worth, integrity, and finding light in darkness." },
new Book { Id = 58, Title = "Iblees", Author = "Nemrah Ahmed", AuthorId = 6, CategoryId = 2, Price = 1400, StockQuantity = 21, IsFeatured = false, ImageUrl = "/images/Iblees.jpeg", Description = "A thought-provoking psychological thriller exploring pride and redemption." },
new Book { Id = 59, Title = "Pahari Ka Qaidi", Author = "Nemrah Ahmed", AuthorId = 6, CategoryId = 2, Price = 1380, StockQuantity = 18, IsFeatured = false, ImageUrl = "/images/Pahari Ka Qaidi.jpeg", Description = "A gripping novella filled with suspense, loyalty, and unexpected twists." },
new Book { Id = 60, Title = "Mere Khwabon Ka Shajar", Author = "Nemrah Ahmed", AuthorId = 6, CategoryId = 2, Price = 1420, StockQuantity = 17, IsFeatured = false, ImageUrl = "/images/Mere Khwabon ka Shajar.jpeg", Description = "A heartwarming story about aspirations, family bonds, and perseverance." },
// === 7. SUMAIRA HAMEED ===
new Book { Id = 61, Title = "Yaaram", Author = "Sumaira Hameed", AuthorId = 7, CategoryId = 2, Price = 1750, StockQuantity = 26, IsFeatured = true, ImageUrl = "/images/Yaaram.jpeg", Description = "A poetic and deeply emotional tale of friendship, love, and destiny." },
new Book { Id = 62, Title = "Tawaf-e-Ishq", Author = "Sumaira Hameed", AuthorId = 7, CategoryId = 2, Price = 1650, StockQuantity = 20, IsFeatured = false, ImageUrl = "/images/Tawaf-e-Ishq.jpeg", Description = "A soulful narrative celebrating pure love, devotion, and spiritual peace." },
new Book { Id = 63, Title = "Mere Khawab Mere Jugnu", Author = "Sumaira Hameed", AuthorId = 7, CategoryId = 2, Price = 1550, StockQuantity = 19, IsFeatured = false, ImageUrl = "/images/Mere Khawab Mere Jugnu.jpeg", Description = "A gentle, heartwarming story about chasing dreams and holding onto hope." },
new Book { Id = 64, Title = "Maseel", Author = "Sumaira Hameed", AuthorId = 7, CategoryId = 2, Price = 1500, StockQuantity = 18, IsFeatured = false, ImageUrl = "/images/Maseel.jpeg", Description = "An inspiring story of strength, dignity, and enduring relationships." },
new Book { Id = 65, Title = "Mohabbat Man Mehram", Author = "Sumaira Hameed", AuthorId = 7, CategoryId = 2, Price = 1580, StockQuantity = 21, IsFeatured = false, ImageUrl = "/images/Mohabbat Man Mehram.jpeg", Description = "A tender romance exploring trust, understanding, and emotional depth." },
new Book { Id = 66, Title = "Aik Khat", Author = "Sumaira Hameed", AuthorId = 7, CategoryId = 2, Price = 1350, StockQuantity = 16, IsFeatured = false, ImageUrl = "/images/Aik Khat.jpeg", Description = "A touching story woven around unspoken feelings and a memorable letter." },
new Book { Id = 67, Title = "Bharam Baqa Batil", Author = "Sumaira Hameed", AuthorId = 7, CategoryId = 2, Price = 1620, StockQuantity = 17, IsFeatured = false, ImageUrl = "/images/Bharam Baqa Batil.jpeg", Description = "A profound novel examining illusions, truth, and human resilience." },
new Book { Id = 68, Title = "Bogi No. 12", Author = "Sumaira Hameed", AuthorId = 7, CategoryId = 2, Price = 1450, StockQuantity = 15, IsFeatured = false, ImageUrl = "/images/Bogi No.12.jpeg", Description = "A captivating train journey bringing strangers and destinies together." },
// === 8. NOOR RAJPOOT ===
new Book { Id = 71, Title = "Bakht", Author = "Noor Rajpoot", AuthorId = 8, CategoryId = 2, Price = 1700, StockQuantity = 24, IsFeatured = true, ImageUrl = "/images/Bakht.jpeg", Description = "An inspiring journey of a determined woman carving her own destiny against all odds." },
new Book { Id = 72, Title = "Rah-e-Noor", Author = "Noor Rajpoot", AuthorId = 8, CategoryId = 2, Price = 1650, StockQuantity = 22, IsFeatured = false, ImageUrl = "/images/Rah-e-Noor.jpeg", Description = "A heartwarming story of faith, hope, and finding light through life's trials." },
new Book { Id = 73, Title = "Ankaboot", Author = "Noor Rajpoot", AuthorId = 8, CategoryId = 2, Price = 1600, StockQuantity = 20, IsFeatured = false, ImageUrl = "/images/Ankaboot.jpeg", Description = "A gripping tale of tangled relationships, truth, and emotional strength." },
new Book { Id = 74, Title = "Main Anmol", Author = "Noor Rajpoot", AuthorId = 8, CategoryId = 2, Price = 1550, StockQuantity = 19, IsFeatured = false, ImageUrl = "/images/Main Anmol.jpeg", Description = "A moving story celebrating self-respect, resilience, and inner courage." },
new Book { Id = 75, Title = "Ummul Yaqeen", Author = "Noor Rajpoot", AuthorId = 8, CategoryId = 2, Price = 1580, StockQuantity = 18, IsFeatured = false, ImageUrl = "/images/Ummul Yaqeen.jpeg", Description = "A soulful novel highlighting unwavering belief and quiet perseverance." },
new Book { Id = 76, Title = "Wali", Author = "Noor Rajpoot", AuthorId = 8, CategoryId = 2, Price = 1620, StockQuantity = 21, IsFeatured = false, ImageUrl = "/images/Wali.jpeg", Description = "A compelling narrative of loyalty, protection, and heartfelt devotion." },
// === 9. MEHR-UN-NISA SHAHMEER ===
new Book { Id = 81, Title = "Bismil", Author = "Mehr-un-Nisa Shahmeer", AuthorId = 9, CategoryId = 2, Price = 1800, StockQuantity = 25, IsFeatured = true, ImageUrl = "/images/Bismil.jpeg", Description = "An intense, unforgettable Urdu novel of passion, betrayal, and redemption." },
new Book { Id = 82, Title = "Sulphite", Author = "Mehr-un-Nisa Shahmeer", AuthorId = 9, CategoryId = 2, Price = 1750, StockQuantity = 23, IsFeatured = false, ImageUrl = "/images/Sulphite.jpeg", Description = "A gripping story filled with sharp wit, complex characters, and deep emotion." },
new Book { Id = 83, Title = "Khayal-e-Yaar", Author = "Mehr-un-Nisa Shahmeer", AuthorId = 9, CategoryId = 2, Price = 1650, StockQuantity = 20, IsFeatured = false, ImageUrl = "/images/Khayal -e-Yaar.jpeg", Description = "A romantic and emotional tale exploring devotion and second chances." },
new Book { Id = 84, Title = "Baab-e-Dehar", Author = "Mehr-un-Nisa Shahmeer", AuthorId = 9, CategoryId = 2, Price = 1720, StockQuantity = 19, IsFeatured = false, ImageUrl = "/images/Baab e Dehar.jpeg", Description = "A powerful narrative weaving together fate, ambition, and family secrets." },
new Book { Id = 85, Title = "Bano", Author = "Mehr-un-Nisa Shahmeer", AuthorId = 9, CategoryId = 2, Price = 1600, StockQuantity = 18, IsFeatured = false, ImageUrl = "/images/Bano.jpeg", Description = "A deeply moving story of strength, grace, and enduring love." },
new Book { Id = 86, Title = "DNA", Author = "Mehr-un-Nisa Shahmeer", AuthorId = 9, CategoryId = 2, Price = 1680, StockQuantity = 17, IsFeatured = false, ImageUrl = "/images/DNA.jpeg", Description = "A thrilling contemporary drama full of mystery and unforgettable twists." },
new Book { Id = 87, Title = "Tulip", Author = "Mehr-un-Nisa Shahmeer", AuthorId = 9, CategoryId = 2, Price = 1550, StockQuantity = 16, IsFeatured = false, ImageUrl = "/images/Tulip.jpeg", Description = "A delicate yet powerful story of resilience, hope, and new beginnings." }
);
        }
    }
}

