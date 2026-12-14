using System.ComponentModel.DataAnnotations;

namespace StudentManagementMVC.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="the name is required ")]
        [StringLength(100,MinimumLength =5,ErrorMessage ="the Strength of String is max 100 min 5")]
        public string Name { get; set; }
        [Range(18,50)]
        public int Age { get; set; }
    }
}
