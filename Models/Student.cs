using System.ComponentModel.DataAnnotations;
namespace Day18Api.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Required]
        public string? Name { get; set; }
        [Range(1, 100)]
        public int Age { get; set; }
    }
}