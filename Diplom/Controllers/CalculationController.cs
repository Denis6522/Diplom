using Diplom.Models;
using Diplom.Data;
using Diplom.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Diplom.Controllers
{
    public class CalculationController : Controller
    {
        private readonly ICalculationService _calculationService;
        private readonly ApplicationDbContext _context;

        public CalculationController(ICalculationService calculationService, ApplicationDbContext context)
        {
            _calculationService = calculationService;
            _context = context;
        }

        // Главная страница
        public IActionResult Index()
        {
            ViewData["CalculationTypes"] = new List<string> { "primary", "detailed" };
            return View();
        }

        // Страница первичного расчёта
        public async Task<IActionResult> Primary()
        {
            // ТОЛЬКО те типы, которые нужны для первичного расчёта
            ViewBag.WorkTypes = await _context.WorkTypes.ToListAsync();
            ViewBag.SectionTypes = await _context.SectionTypes.ToListAsync();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Primary(Calculation calculation)
        {
            if (ModelState.IsValid)
            {
                var result = await _calculationService.CalculatePrimaryAsync(calculation);
                return RedirectToAction("Result", new { id = result.Id });
            }

            ViewBag.WorkTypes = await _context.WorkTypes.ToListAsync();
            ViewBag.SectionTypes = await _context.SectionTypes.ToListAsync();

            return View(calculation);
        }

        // Страница детального расчёта
        public async Task<IActionResult> Detailed()
        {
            // ВСЕ типы для детального расчёта
            ViewBag.WorkTypes = await _context.WorkTypes.ToListAsync();
            ViewBag.WireTypes = await _context.WireTypes.ToListAsync();
            ViewBag.TerrainTypes = await _context.TerrainTypes.ToListAsync();
            ViewBag.SectionTypes = await _context.SectionTypes.ToListAsync();
            ViewBag.SupportTypes = await _context.SupportTypes.ToListAsync();
            ViewBag.Clients = await _context.Clients.ToListAsync();
            ViewBag.Teams = await _context.Teams.ToListAsync();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Detailed(Calculation calculation)
        {
            if (ModelState.IsValid)
            {
                var result = await _calculationService.CalculateDetailedAsync(calculation);
                return RedirectToAction("Result", new { id = result.Id });
            }

            ViewBag.WorkTypes = await _context.WorkTypes.ToListAsync();
            ViewBag.WireTypes = await _context.WireTypes.ToListAsync();
            ViewBag.TerrainTypes = await _context.TerrainTypes.ToListAsync();
            ViewBag.SectionTypes = await _context.SectionTypes.ToListAsync();
            ViewBag.SupportTypes = await _context.SupportTypes.ToListAsync();
            ViewBag.Clients = await _context.Clients.ToListAsync();
            ViewBag.Teams = await _context.Teams.ToListAsync();

            return View(calculation);
        }

        // История расчётов
        public async Task<IActionResult> History()
        {
            var calculations = await _calculationService.GetCalculationHistoryAsync();
            return View(calculations);
        }

        // Результат расчёта
        public async Task<IActionResult> Result(int id)
        {
            var calculation = await _calculationService.GetCalculationByIdAsync(id);
            if (calculation == null)
            {
                return NotFound();
            }

            return View(calculation);
        }

        [HttpDelete("/Calculation/DeleteCalculation/{id}")]
        public async Task<IActionResult> DeleteCalculation(int id)
        {
            try
            {
                var calculation = await _context.Calculations.FindAsync(id);
                if (calculation == null)
                    return Json(new { success = false, message = "Расчёт не найден." });

                _context.Calculations.Remove(calculation);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Расчёт удалён." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Ошибка: " + ex.Message });
            }
        }
    }
}