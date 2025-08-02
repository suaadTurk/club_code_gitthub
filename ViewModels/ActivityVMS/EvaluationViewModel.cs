using System.ComponentModel.DataAnnotations;

namespace Club_App.ViewModels.ActivityVMS
{
    public class EvaluationViewModel
    {
        public int ActivityId { get; set; }

        [Required(ErrorMessage = "Evaluation date is required")]
        [DataType(DataType.Date)]
        public DateTime EvaluationDate { get; set; }

        [Required(ErrorMessage = "Evaluation score is required")]
        [Range(0, 100, ErrorMessage = "Score must be between 0 and 100")]
        public decimal EvaluationScore { get; set; }

        [Required(ErrorMessage = "Evaluation level is required")]
        public string EvaluationLevel { get; set; }
    }
}
