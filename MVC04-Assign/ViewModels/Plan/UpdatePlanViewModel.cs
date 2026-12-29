using System.ComponentModel.DataAnnotations;

namespace MVC04_Assign.ViewModels.Plan
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Name")]
        public string PlanName { get; set; } = default!;
        [Required(ErrorMessage ="Description Is Required")]
        [StringLength(200 , MinimumLength =5 , ErrorMessage ="Description must be between 5 and 200 Caracters")]
        public string Description { get; set; } = default!;
        [Display(Name = "Duration (Days)")]
        [Range(1,365,ErrorMessage ="Duration Days Must be between 1 and 365")]
        public int DurationDays { get; set; }
        [Display(Name = "Price(EGP)")]
        [Required]
        public decimal Price { get; set; }
    }
}
