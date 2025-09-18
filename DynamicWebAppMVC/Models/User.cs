using System.ComponentModel.DataAnnotations;

namespace DynamicWebAppMVC.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı zorunludur")]
        [MinLength(3, ErrorMessage = "En az 3 karakter olmalı")]
        public string Username { get; set; } = string.Empty;

        // DEMO: düz metin (ileride hash'e çevireceğiz)
        [Required(ErrorMessage = "Şifre zorunludur")]
        [MinLength(4, ErrorMessage = "En az 4 karakter olmalı")]
        public string Password { get; set; } = string.Empty;
    }
}
