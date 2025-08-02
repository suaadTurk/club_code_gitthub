using System.ComponentModel.DataAnnotations;

namespace Club_App.ViewModels.AdminVMs
{
    public class ProfileVM
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "الاسم الأول مطلوب")]
        [Display(Name = "الاسم الأول")]
        public string UserFname { get; set; }

        [Required(ErrorMessage = "الاسم الأخير مطلوب")]
        [Display(Name = "الاسم الأخير")]
        public string UserLname { get; set; }

        [Required(ErrorMessage = "رقم الجوال مطلوب")]
        [RegularExpression(@"^05[0-9]{8}$", ErrorMessage = "يجب أن يبدأ رقم الجوال بـ 05 ويتكون من 10 أرقام")]
        [Display(Name = "رقم الجوال")]
        public string UserPhoneNumber { get; set; }

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "بريد إلكتروني غير صالح")]
        [Display(Name = "البريد الإلكتروني")]
        public string UserEmail { get; set; }

        // Remove all validation attributes from password fields
        [DataType(DataType.Password)]
        [Display(Name = "كلمة المرور الجديدة (اختياري)")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "تأكيد كلمة المرور")]
        public string ConfirmPassword { get; set; }
    }
}