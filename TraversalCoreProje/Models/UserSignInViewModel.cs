using System.ComponentModel.DataAnnotations;

namespace TraversalCoreProje.Models
{
    public class UserSignInViewModel
    {
        [Required(ErrorMessage = "Bu alan boş geçilemez")]
        public string UserName { get; set; }


        [Required(ErrorMessage = "Bu alan boş geçilemez")]
        public string Password { get; set; }
    }
}
