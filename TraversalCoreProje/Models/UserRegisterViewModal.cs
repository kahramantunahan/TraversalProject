using System.ComponentModel.DataAnnotations;

namespace TraversalCoreProje.Models
{
    public class UserRegisterViewModal
    {
        [Required(ErrorMessage = "Bu alan boş geçilemez")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Bu alan boş geçilemez")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Bu alan boş geçilemez")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Bu alan boş geçilemez")]
        public string Mail { get; set; }

        [Required(ErrorMessage = "Bu alan boş geçilemez")]
        public string Password { get; set; }

        [Compare("Password",ErrorMessage ="Şifreler uyuşmuyor!")]
        [Required(ErrorMessage = "Şifreyi tekar giriniz")]
        public string ConfirmPassword { get; set; }
    }
}
