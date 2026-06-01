using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Diplom.Models
{
    public class Calculation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CalculationType { get; set; } = "primary"; // Значение по умолчанию

        public DateTime CalculationDate { get; set; } = DateTime.Now;

        // ОСНОВНЫЕ параметры (для всех расчётов)
        [Required(ErrorMessage = "Длина провода обязательна")]
        [Range(1, 10000, ErrorMessage = "Длина должна быть от 1 до 10000 метров")]
        public int WireLength { get; set; } = 100; // Значение по умолчанию

        [Required(ErrorMessage = "Тип работ обязателен")]
        public int WorkTypeId { get; set; }

        [Required(ErrorMessage = "Сечение провода обязательно")]
        public int SectionTypeId { get; set; }

        // Дополнительные параметры (для детального расчёта)
        public int? TerrainTypeId { get; set; }
        public int? WireTypeId { get; set; }
        public int? SupportTypeId { get; set; }
        public int? ClientId { get; set; }
        public int? TeamId { get; set; }

        // Результаты
        public decimal TotalCost { get; set; }
        public string? Notes { get; set; }

        // Навигационные свойства
        [ForeignKey("WorkTypeId")]
        public virtual WorkType? WorkType { get; set; }

        [ForeignKey("SectionTypeId")]
        public virtual SectionType? SectionType { get; set; }

        [ForeignKey("TerrainTypeId")]
        public virtual TerrainType? TerrainType { get; set; }

        [ForeignKey("WireTypeId")]
        public virtual WireType? WireType { get; set; }

        [ForeignKey("SupportTypeId")]
        public virtual SupportType? SupportType { get; set; }

        [ForeignKey("ClientId")]
        public virtual Client? Client { get; set; }

        [ForeignKey("TeamId")]
        public virtual Team? Team { get; set; }
    }
}