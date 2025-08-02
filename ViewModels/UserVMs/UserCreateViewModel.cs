using System.ComponentModel.DataAnnotations;

    namespace Club_App.ViewModels.UserVMs
    {
        public class UserCreateViewModel
        {
            [Required]
            public string UserFname { get; set; }

            [Required]
            public string UserLname { get; set; }

            [Required]
            [EmailAddress]
            public string UserEmail { get; set; }

            [Required]
            [RegularExpression(@"^05\d{8}$")]
            public string UserPhoneNumber { get; set; }

            [Required]
            public int UserRoleId { get; set; }

            public int? ClubId { get; set; }

            [Required]
            [MinLength(6)]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Required]
            [Compare("Password")]
            [DataType(DataType.Password)]
            public string ConfirmPassword { get; set; }
        }
    }

