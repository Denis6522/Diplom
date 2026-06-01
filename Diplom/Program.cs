using Diplom.Data;
using Diplom.Models;
using Diplom.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICalculationService, CalculationService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Calculation}/{action=Index}/{id?}");

// Инициализация базы данных
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Автоматически создаёт базу данных и применяет миграции
    dbContext.Database.EnsureCreated();


    if (!dbContext.WorkTypes.Any())
    {
        Console.WriteLine("Добавляем данные для WorkTypes...");

        dbContext.WorkTypes.AddRange(
            new WorkType { Id = 1, Name = "Воздушная линия", Description = "Прокладка воздушной линии", BaseCost = 5000 },
            new WorkType { Id = 2, Name = "Кабельная линия", Description = "Прокладка кабельной линии", BaseCost = 4000 },
            new WorkType { Id = 3, Name = "Трансформатор", Description = "Произвести работы с трансформатором", BaseCost = 3000 }
        );
    }

    // Проверяем и добавляем TerrainTypes, если их нет
    if (!dbContext.TerrainTypes.Any())
    {
        Console.WriteLine("Добавляем данные для TerrainTypes...");

        dbContext.TerrainTypes.AddRange(
            new TerrainType { Id = 1, Name = "Город", Description = "Городская местность", WorkCost = 1000 },
            new TerrainType { Id = 2, Name = "Луга", Description = "Луговая местность", WorkCost = 1500 },
            new TerrainType { Id = 3, Name = "Болота", Description = "Болотистая местность", WorkCost = 2500 }
        );
    }

    // Проверяем и добавляем WireTypes, если их нет
    if (!dbContext.WireTypes.Any())
    {
        Console.WriteLine("Добавляем данные для WireTypes...");

        dbContext.WireTypes.AddRange(
            new WireType { Id = 1, Name = "Изолированный", Description = "Изолированный провод", CostPerMeter = 150 },
            new WireType { Id = 2, Name = "Неизолированный", Description = "Неизолированный провод", CostPerMeter = 100 }
        );
    }

    // Проверяем и добавляем SectionTypes, если их нет
    if (!dbContext.SectionTypes.Any())
    {
        Console.WriteLine("Добавляем данные для SectionTypes...");

        dbContext.SectionTypes.AddRange(
            new SectionType { Id = 1, Name = "16 мм²", Description = "Промышленное оборудование", AdditionalCost = 350 },
            new SectionType { Id = 2, Name = "25 мм²", Description = "Магистральные линии", AdditionalCost = 500 }
        );
    }

    // Проверяем и добавляем SupportTypes, если их нет
    if (!dbContext.SupportTypes.Any())
    {
        Console.WriteLine("Добавляем данные для SupportTypes...");

        dbContext.SupportTypes.AddRange(
            new SupportType { Id = 1, Name = "Деревянная", Description = "Стойка железобетонная 9.5м", InstallationCost = 15000 },
            new SupportType { Id = 2, Name = "Железобетонная", Description = "Стойка железобетонная 11м", InstallationCost = 20000 },
            new SupportType { Id = 3, Name = "Металлическая", Description = "Металлическая опора", InstallationCost = 25000 }
        );
    }

    // Проверяем и добавляем Clients, если их нет
    if (!dbContext.Clients.Any())
    {
        Console.WriteLine("Добавляем данные для Clients...");

        dbContext.Clients.AddRange(
            new Client { Id = 1, FullName = "Иванов Иван Иванович", Phone = "+7 (123) 456-78-90", Email = "ivanov@example.com" },
            new Client { Id = 2, FullName = "Петров Петр Петрович", Phone = "+7 (234) 567-89-01", Email = "petrov@example.com" },
            new Client { Id = 3, FullName = "Сидорова Анна Владимировна", Phone = "+7 (345) 678-90-12", Email = "sidorova@example.com" }
        );
    }

    // Проверяем и добавляем Teams, если их нет
    if (!dbContext.Teams.Any())
    {
        Console.WriteLine("Добавляем данные для Teams...");

        dbContext.Teams.AddRange(
            new Team { Id = 1, Name = "Бригада №1", WorkerCount = 5, Specialization = "Прокладка кабеля" },
            new Team { Id = 2, Name = "Бригада №2", WorkerCount = 3, Specialization = "Установка опор" },
            new Team { Id = 3, Name = "Бригада №3", WorkerCount = 4, Specialization = "Подключение к сети" }
        );
    }

    // Проверяем и добавляем Workers, если их нет
    if (!dbContext.Workers.Any())
    {
        Console.WriteLine("Добавляем данные для Workers...");

        dbContext.Workers.AddRange(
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

    if (!dbContext.Clients.Any(c => c.Role == "Admin"))
    {
        var admin = new Client
        {
            FullName = "Главный администратор",
            Phone = "+7 (000) 000-00-00",
            Email = "admin@example.com",
            Password = "admin123", // в реальном проекте пароль должен быть сложнее
            CreatedDate = DateTime.Now,
            Role = "Admin"
        };
        dbContext.Clients.Add(admin);
        await dbContext.SaveChangesAsync();
    }

    await dbContext.SaveChangesAsync();
    //app.MapControllers();
}
app.Run();