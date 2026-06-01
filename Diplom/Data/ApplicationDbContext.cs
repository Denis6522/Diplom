using Diplom.Models;
using Microsoft.EntityFrameworkCore;

namespace Diplom.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Calculation> Calculations { get; set; }
        public DbSet<TerrainType> TerrainTypes { get; set; }
        public DbSet<WireType> WireTypes { get; set; }
        public DbSet<SectionType> SectionTypes { get; set; }
        public DbSet<SupportType> SupportTypes { get; set; }
        public DbSet<WorkType> WorkTypes { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Worker> Workers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка связей
            modelBuilder.Entity<Calculation>()
               .HasOne(c => c.WorkType)
               .WithMany()
               .HasForeignKey(c => c.WorkTypeId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Calculation>()
                .HasOne(c => c.SectionType)
                .WithMany()
                .HasForeignKey(c => c.SectionTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Calculation>()
                .HasOne(c => c.TerrainType)
                .WithMany()
                .HasForeignKey(c => c.TerrainTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Calculation>()
                .HasOne(c => c.WireType)
                .WithMany()
                .HasForeignKey(c => c.WireTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Calculation>()
                .HasOne(c => c.SupportType)
                .WithMany()
                .HasForeignKey(c => c.SupportTypeId)
                .OnDelete(DeleteBehavior.Restrict);         

            modelBuilder.Entity<WorkType>().HasData(
                new WorkType { Id = 1, Name = "Воздушная линия", Description = "Прокладка воздушной линии", BaseCost = 5000 },
                new WorkType { Id = 2, Name = "Кабельная линия", Description = "Прокладка кабельной линии", BaseCost = 4000 },
                new WorkType { Id = 3, Name = "Трансформатор", Description = "Произвести работы с трансформатором", BaseCost = 3000 }
            );

            modelBuilder.Entity<TerrainType>().HasData(
                new TerrainType { Id = 1, Name = "Город", Description = "Городская местность", WorkCost = 1000 },
                new TerrainType { Id = 2, Name = "Луга", Description = "Луговая местность", WorkCost = 1500 },
                new TerrainType { Id = 3, Name = "Болота", Description = "Болотистая местность", WorkCost = 2500 }
            );

            modelBuilder.Entity<WireType>().HasData(
                new WireType { Id = 1, Name = "Изолированный", Description = "Изолированный провод", CostPerMeter = 150 },
                new WireType { Id = 2, Name = "Неизолированный", Description = "Неизолированный провод", CostPerMeter = 100 }
            );

            modelBuilder.Entity<SectionType>().HasData(
                new SectionType { Id = 1, Name = "16 мм²", Description = "Промышленное оборудование", AdditionalCost = 350 },
                new SectionType { Id = 2, Name = "25 мм²", Description = "Магистральные линии", AdditionalCost = 500 }
            );

            modelBuilder.Entity<SupportType>().HasData(
                new SupportType { Id = 1, Name = "Деревянная", Description = "Стойка железобетонная 9.5м", InstallationCost = 15000 },
                new SupportType { Id = 2, Name = "Железобетонная", Description = "Стойка железобетонная 11м", InstallationCost = 20000 },
                new SupportType { Id = 3, Name = "Металлическая", Description = "Металлическая опора", InstallationCost = 25000 }
            );

            modelBuilder.Entity<Client>().HasData(
                new Client { Id = 1, FullName = "Иванов Иван Иванович", Phone = "+7 (123) 456-78-90", Email = "ivanov@example.com" },
                new Client { Id = 2, FullName = "Петров Петр Петрович", Phone = "+7 (234) 567-89-01", Email = "petrov@example.com" },
                new Client { Id = 3, FullName = "Сидорова Анна Владимировна", Phone = "+7 (345) 678-90-12", Email = "sidorova@example.com" }
            );

            modelBuilder.Entity<Team>().HasData(
                new Team { Id = 1, Name = "Бригада №1", WorkerCount = 5, Specialization = "Прокладка кабеля" },
                new Team { Id = 2, Name = "Бригада №2", WorkerCount = 3, Specialization = "Установка опор" },
                new Team { Id = 3, Name = "Бригада №3", WorkerCount = 4, Specialization = "Подключение к сети" }
            );

            modelBuilder.Entity<Worker>().HasData(
            // Бригада №1
            new Worker { Id = 1, FullName = "Смирнов Алексей Петрович", Position = "Старший электрик", TeamId = 1 },
            new Worker { Id = 2, FullName = "Козлов Дмитрий Сергеевич", Position = "Электрик", TeamId = 1 },
            new Worker { Id = 3, FullName = "Новикова Ольга Игоревна", Position = "Инженер", TeamId = 1 },
            new Worker { Id = 4, FullName = "Федоров Иван Васильевич", Position = "Монтажник", TeamId = 1 },
            new Worker { Id = 5, FullName = "Григорьева Елена Михайловна", Position = "Техник", TeamId = 1 },

            // Бригада №2
            new Worker { Id = 6, FullName = "Павлов Сергей Анатольевич", Position = "Бригадир", TeamId = 2 },
            new Worker { Id = 7, FullName = "Соколов Андрей Викторович", Position = "Монтажник опор", TeamId = 2 },
            new Worker { Id = 8, FullName = "Лебедев Максим Олегович", Position = "Сварщик", TeamId = 2 },

            // Бригада №3
            new Worker { Id = 9, FullName = "Морозова Татьяна Владимировна", Position = "Инженер-электрик", TeamId = 3 },
            new Worker { Id = 10, FullName = "Волков Павел Ильич", Position = "Электрик", TeamId = 3 },
            new Worker { Id = 11, FullName = "Алексеев Константин Дмитриевич", Position = "Техник по подключению", TeamId = 3 },
            new Worker { Id = 12, FullName = "Егорова Марина Сергеевна", Position = "Контроллер качества", TeamId = 3 }
            );
        }
    }
}
 