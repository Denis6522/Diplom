using Diplom.Data;
using Diplom.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Diplom.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Главная страница админ-панели
        public async Task<IActionResult> Index()
        {
            var model = new AdminDashboardViewModel
            {
                TerrainTypesCount = await _context.TerrainTypes.CountAsync(),
                WireTypesCount = await _context.WireTypes.CountAsync(),
                WorkTypesCount = await _context.WorkTypes.CountAsync(),
                CalculationsCount = await _context.Calculations.CountAsync(),
                ClientsCount = await _context.Clients.CountAsync(),
                TeamsCount = await _context.Teams.CountAsync(),
                SectionTypesCount = await _context.SectionTypes.CountAsync(),
                SupportTypesCount = await _context.SupportTypes.CountAsync(),
                WorkersCount = _context.Workers.Count()
            };

            return View(model);
        }

        // GET: Admin/CheckDatabase
        [HttpGet("CheckDatabase")]
        public async Task<IActionResult> CheckDatabase()
        {
            try
            {
                var canConnect = await _context.Database.CanConnectAsync();
                return Json(new
                {
                    connected = canConnect,
                    message = canConnect ? "База данных активна" : "Нет соединения с базой данных"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    connected = false,
                    message = "Ошибка подключения к БД",
                    error = ex.Message
                });
            }
        }

        // ---- Типы местности ----
        [HttpGet]
        public async Task<IActionResult> GetTerrainTypes()
        {
            var terrainTypes = await _context.TerrainTypes.ToListAsync();
            return Json(terrainTypes);
        }

        [HttpPost]
        public async Task<IActionResult> SaveTerrainType([FromBody] TerrainType terrainType)
        {
            if (terrainType.Id == 0)
                _context.TerrainTypes.Add(terrainType);
            else
                _context.TerrainTypes.Update(terrainType);

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Тип местности сохранен" });
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteTerrainType(int id)
        {
            try
            {
                var terrainType = await _context.TerrainTypes.FindAsync(id);
                if (terrainType == null)
                    return Json(new { success = false, message = "Тип местности не найден." });

                bool isUsed = await _context.Calculations.AnyAsync(c => c.TerrainTypeId == id);
                if (isUsed)
                    return Json(new { success = false, message = "Невозможно удалить, так как данный тип местности используется в расчётах." });

                _context.TerrainTypes.Remove(terrainType);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Тип местности удален" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Ошибка при удалении: " + ex.Message });
            }
        }

        // ---- Типы проводов ----
        [HttpGet]
        public async Task<IActionResult> GetWireTypes()
        {
            var wireTypes = await _context.WireTypes.ToListAsync();
            return Json(wireTypes);
        }

        [HttpPost]
        public async Task<IActionResult> SaveWireType([FromBody] WireType wireType)
        {
            if (wireType.Id == 0)
                _context.WireTypes.Add(wireType);
            else
                _context.WireTypes.Update(wireType);

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Тип провода сохранен" });
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteWireType(int id)
        {
            try
            {
                var wireType = await _context.WireTypes.FindAsync(id);
                if (wireType == null)
                    return Json(new { success = false, message = "Тип провода не найден." });

                bool isUsed = await _context.Calculations.AnyAsync(c => c.WireTypeId == id);
                if (isUsed)
                    return Json(new { success = false, message = "Невозможно удалить, так как данный тип провода используется в расчётах." });

                _context.WireTypes.Remove(wireType);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Тип провода удален" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Ошибка при удалении: " + ex.Message });
            }
        }

        // ---- Типы сечения ----
        [HttpGet]
        public async Task<IActionResult> GetSectionTypes()
        {
            var sectionTypes = await _context.SectionTypes.ToListAsync();
            return Json(sectionTypes);
        }

        [HttpPost]
        public async Task<IActionResult> SaveSectionType([FromBody] SectionType sectionType)
        {
            if (sectionType.Id == 0)
                _context.SectionTypes.Add(sectionType);
            else
                _context.SectionTypes.Update(sectionType);

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Тип сечения сохранен" });
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteSectionType(int id)
        {
            try
            {
                var sectionType = await _context.SectionTypes.FindAsync(id);
                if (sectionType == null)
                    return Json(new { success = false, message = "Тип сечения не найден." });

                bool isUsed = await _context.Calculations.AnyAsync(c => c.SectionTypeId == id);
                if (isUsed)
                    return Json(new { success = false, message = "Невозможно удалить, так как данный тип сечения используется в расчётах." });

                _context.SectionTypes.Remove(sectionType);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Тип сечения удален" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Ошибка при удалении: " + ex.Message });
            }
        }

        // ---- Типы опор ----
        [HttpGet]
        public async Task<IActionResult> GetSupportTypes()
        {
            var supportTypes = await _context.SupportTypes.ToListAsync();
            return Json(supportTypes);
        }

        [HttpPost]
        public async Task<IActionResult> SaveSupportType([FromBody] SupportType supportType)
        {
            if (supportType.Id == 0)
                _context.SupportTypes.Add(supportType);
            else
                _context.SupportTypes.Update(supportType);

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Тип опор сохранен" });
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteSupportType(int id)
        {
            try
            {
                var supportType = await _context.SupportTypes.FindAsync(id);
                if (supportType == null)
                    return Json(new { success = false, message = "Тип опор не найден." });

                bool isUsed = await _context.Calculations.AnyAsync(c => c.SupportTypeId == id);
                if (isUsed)
                    return Json(new { success = false, message = "Невозможно удалить, так как данный тип опор используется в расчётах." });

                _context.SupportTypes.Remove(supportType);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Тип опор удален" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Ошибка при удалении: " + ex.Message });
            }
        }

        // ---- Типы работ ----
        [HttpGet]
        public async Task<IActionResult> GetWorkTypes()
        {
            var workTypes = await _context.WorkTypes.ToListAsync();
            return Json(workTypes);
        }

        [HttpPost]
        public async Task<IActionResult> SaveWorkType([FromBody] WorkType workType)
        {
            if (workType.Id == 0)
                _context.WorkTypes.Add(workType);
            else
                _context.WorkTypes.Update(workType);

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Тип работ сохранен" });
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteWorkType(int id)
        {
            try
            {
                var workType = await _context.WorkTypes.FindAsync(id);
                if (workType == null)
                    return Json(new { success = false, message = "Тип работ не найден." });

                bool isUsed = await _context.Calculations.AnyAsync(c => c.WorkTypeId == id);
                if (isUsed)
                    return Json(new { success = false, message = "Невозможно удалить, так как данный тип работ используется в расчётах." });

                _context.WorkTypes.Remove(workType);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Тип работ удален" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Ошибка при удалении: " + ex.Message });
            }
        }

        // ---- Клиенты ----
        [HttpGet]
        public async Task<IActionResult> GetClients()
        {
            var clients = await _context.Clients.ToListAsync();
            return Json(clients);
        }

        [HttpPost]
        public async Task<IActionResult> SaveClient([FromBody] Client client)
        {
            if (client.Id == 0)
            {
                client.CreatedDate = DateTime.Now;
                _context.Clients.Add(client);
            }
            else
            {
                var existing = await _context.Clients.FindAsync(client.Id);
                if (existing == null)
                    return Json(new { success = false, message = "Клиент не найден" });

                existing.FullName = client.FullName;
                existing.Phone = client.Phone;
                existing.Email = client.Email;
                existing.DiscountPercentage = client.DiscountPercentage;
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Клиент сохранен" });
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteClient(int id)
        {
            try
            {
                var client = await _context.Clients.FindAsync(id);
                if (client == null)
                    return Json(new { success = false, message = "Клиент не найден." });

                bool isUsed = await _context.Calculations.AnyAsync(c => c.ClientId == id);
                if (isUsed)
                    return Json(new { success = false, message = "Невозможно удалить, так как данный клиент участвует в расчётах." });

                _context.Clients.Remove(client);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Клиент удален" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Ошибка при удалении: " + ex.Message });
            }
        }

        // ---- Бригады ----
        [HttpGet]
        public async Task<IActionResult> GetTeams()
        {
            var teams = await _context.Teams.ToListAsync();
            return Json(teams);
        }

        [HttpPost]
        public async Task<IActionResult> SaveTeam([FromBody] Team team)
        {
            if (team.Id == 0)
                _context.Teams.Add(team);
            else
                _context.Teams.Update(team);

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Бригада сохранена" });
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteTeam(int id)
        {
            try
            {
                var team = await _context.Teams.FindAsync(id);
                if (team == null)
                    return Json(new { success = false, message = "Бригада не найдена." });
                               
                bool isUsed = await _context.Calculations.AnyAsync(c => c.TeamId == id);
                if (isUsed)
                    return Json(new { success = false, message = "Невозможно удалить, так как бригада участвует в расчётах." });

                _context.Teams.Remove(team);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Бригада удалена" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Ошибка при удалении: " + ex.Message });
            }
        }

        // ---- Рабочие ----
        [HttpGet("Workers")]
        public IActionResult Workers()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetWorkers()
        {
            var workers = await _context.Workers.ToListAsync();
            return Json(workers);
        }

        [HttpPost]
        public async Task<IActionResult> SaveWorker([FromBody] Worker worker)
        {
            if (worker.Id == 0)
                _context.Workers.Add(worker);
            else
                _context.Workers.Update(worker);

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Рабочий сохранен" });
        }

        [HttpDelete] // убрали "DeleteWorker" из шаблона
        public async Task<IActionResult> DeleteWorker(int id)
        {
            try
            {
                var worker = await _context.Workers.FindAsync(id);
                if (worker == null)
                    return Json(new { success = false, message = "Рабочий не найден." });

                _context.Workers.Remove(worker);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Рабочий удален" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Ошибка при удалении: " + ex.Message });
            }
        }

        [HttpGet("TeamWorkers")]
        public async Task<IActionResult> TeamWorkers(int id)
        {
            var team = await _context.Teams
                .Include(t => t.Workers)
                .FirstOrDefaultAsync(t => t.Id == id);
            if (team == null)
                return NotFound();

            ViewBag.TeamName = team.Name;
            ViewBag.TeamId = team.Id;
            return View(team.Workers);
        }

        // ---- Страницы управления ----
        public IActionResult TerrainTypes() => View();
        public IActionResult WireTypes() => View();
        public IActionResult SectionTypes() => View();
        public IActionResult SupportTypes() => View();
        public IActionResult WorkTypes() => View();
        public IActionResult Clients() => View();
        public IActionResult Teams() => View();
    }

    public class AdminDashboardViewModel
    {
        public int TerrainTypesCount { get; set; }
        public int WireTypesCount { get; set; }
        public int WorkTypesCount { get; set; }
        public int CalculationsCount { get; set; }
        public int ClientsCount { get; set; }
        public int TeamsCount { get; set; }
        public int SectionTypesCount { get; set; }
        public int SupportTypesCount { get; set; }
        public int WorkersCount { get; set; }
    }
}