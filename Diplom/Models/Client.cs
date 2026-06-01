using System.ComponentModel.DataAnnotations;

namespace Diplom.Models
{
    public class Client
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "ФИО обязательно")]
        [StringLength(60, MinimumLength = 3, ErrorMessage = "ФИО должно содержать от 3 до 60 символов")]
        [RegularExpression(@"^[А-Яа-яA-Za-z][А-Яа-яA-Za-z\s\-]*$", ErrorMessage = "ФИО должно начинаться с буквы и содержать только буквы, пробелы и дефисы")]
        [Display(Name = "ФИО")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Телефон обязателен")]
        [RegularExpression(@"^\+7\d{10}$", ErrorMessage = "Телефон должен быть в формате +7 и содержать 10 цифр после +7 (например, +79991234567)")]
        [Display(Name = "Телефон")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Email обязателен")]
        [StringLength(60, MinimumLength = 3, ErrorMessage = "Email должен содержать от 3 до 60 символов")]
        [EmailAddress(ErrorMessage = "Некорректный формат email")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public decimal? DiscountPercentage { get; set; }

        [StringLength(30, MinimumLength = 4, ErrorMessage = "Пароль должен быть от 4 до 30 символов")]
        public string? Password { get; set; }

        public string Role { get; set; } = "User";
    }
}