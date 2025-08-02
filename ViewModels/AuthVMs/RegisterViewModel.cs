using Club_App.Controllers;
using Club_App.Validations;
using System.ComponentModel.DataAnnotations;

namespace Club_App.ViewModels.AuthVMs
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "اسم المستخدم مطلوب")]
        [StringLength(100, ErrorMessage = "يجب ألا يتجاوز اسم المستخدم 100 حرف")]
        public string Username { get; set; }

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صالح")]
        public string Email { get; set; }

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "يجب أن تتكون كلمة المرور من 8 أحرف على الأقل")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "كلمة المرور وتأكيدها غير متطابقين")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "نوع المستخدم مطلوب")]
        public string UserType { get; set; }

        [SaudiPhoneNumber(ErrorMessage = "رقم الهاتف غير صالح")]
        public string PhoneNumber { get; set; }
    }
}
