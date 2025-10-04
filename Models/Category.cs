using System.ComponentModel.DataAnnotations;

namespace session1.Models
{
    public class Category
    {
       public int id {  get; set; }
        [Required]
        [MinLength(3)]
        [MaxLength(10)]
        public string name { get; set; }

        public string description { get; set; } = "this is the defult description";

    }
}
