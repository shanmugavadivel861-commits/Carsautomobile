using System.ComponentModel.DataAnnotations;

namespace Cars.web.Models
{
    public class Brand
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Display (Name ="Established Year")]
        public int Establishedyear { get; set; }

        [Display(Name = "Logo")]
        public string Logo { get; set; }
    }
}
