using Diplom.Models;
using Diplom.Data;
using Microsoft.EntityFrameworkCore;

namespace Diplom.Services
{
    public interface ICalculationService
    {
        Task<Calculation> CalculatePrimaryAsync(Calculation calculation);
        Task<Calculation> CalculateDetailedAsync(Calculation calculation);
        Task<List<Calculation>> GetCalculationHistoryAsync();
        Task<Calculation> GetCalculationByIdAsync(int id);
    }

    public class CalculationService : ICalculationService
    {
        private readonly ApplicationDbContext _context;

        public CalculationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Calculation> CalculatePrimaryAsync(Calculation calculation)
        {
            calculation.CalculationType = "primary";

            // Получаем данные ТОЛЬКО для первичного расчёта
            var workType = await _context.WorkTypes.FindAsync(calculation.WorkTypeId);
            var sectionType = await _context.SectionTypes.FindAsync(calculation.SectionTypeId);

            // ПЕРВИЧНЫЙ РАСЧЁТ: только базовая стоимость работ + материал по сечению
            decimal baseCost = workType?.BaseCost ?? 0;
            decimal materialCost = (sectionType?.AdditionalCost ?? 0) * calculation.WireLength;

            calculation.TotalCost = baseCost + materialCost;

            _context.Calculations.Add(calculation);
            await _context.SaveChangesAsync();

            return calculation;
        }

        public async Task<Calculation> CalculateDetailedAsync(Calculation calculation)
        {
            calculation.CalculationType = "detailed";

            // Получаем ВСЕ необходимые данные для детального расчёта
            var workType = await _context.WorkTypes.FindAsync(calculation.WorkTypeId);
            var wireType = await _context.WireTypes.FindAsync(calculation.WireTypeId);
            var terrainType = await _context.TerrainTypes.FindAsync(calculation.TerrainTypeId);
            var sectionType = await _context.SectionTypes.FindAsync(calculation.SectionTypeId);
            var supportType = await _context.SupportTypes.FindAsync(calculation.SupportTypeId);


            // ДЕТАЛЬНЫЙ РАСЧЁТ: все параметры
            // Добавляем получение бригады
            Team team = null;
            if (calculation.TeamId.HasValue)
            {
                team = await _context.Teams.FindAsync(calculation.TeamId.Value);
            }
            decimal baseCost = workType?.BaseCost ?? 0;
            decimal materialCost = (wireType?.CostPerMeter ?? 0) * calculation.WireLength;
            decimal terrainCost = terrainType?.WorkCost ?? 0;
            decimal sectionCost = sectionType?.AdditionalCost ?? 0;
            decimal supportCost = supportType?.InstallationCost ?? 0;
            // Добавляем стоимость за рабочих
            decimal teamCost = (team?.WorkerCount ?? 0) * 100000m;
            // Коэффициент сложности
            decimal complexityFactor = 1.2m;

            calculation.TotalCost = (baseCost + materialCost + terrainCost +
                                   sectionCost + supportCost+ teamCost) * complexityFactor;

            // Применяем скидку клиента, если она есть
            if (calculation.ClientId.HasValue)
            {
                var client = await _context.Clients.FindAsync(calculation.ClientId.Value);
                if (client?.DiscountPercentage > 0)
                {
                    calculation.TotalCost *= (100 - client.DiscountPercentage.Value) / 100;
                }
            }

            _context.Calculations.Add(calculation);
            await _context.SaveChangesAsync();

            return calculation;
        }

        public async Task<List<Calculation>> GetCalculationHistoryAsync()
        {
            return await _context.Calculations
                .Include(c => c.WorkType)
                .Include(c => c.SectionType)
                .OrderByDescending(c => c.CalculationDate)
                .ToListAsync();
        }

        public async Task<Calculation> GetCalculationByIdAsync(int id)
        {
            return await _context.Calculations
                .Include(c => c.WorkType)
                .Include(c => c.SectionType)
                .Include(c => c.WireType)
                .Include(c => c.TerrainType)
                .Include(c => c.SupportType)
                .Include(c => c.Client)
                .Include(c => c.Team)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}