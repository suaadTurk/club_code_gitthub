using System.ComponentModel.DataAnnotations.Schema;

namespace Club_App.Models
{
    public partial class User
    {
        [ForeignKey("ClubId")]
        public virtual Club? Club { get; set; }
    }
}
