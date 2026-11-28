using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorLearning.Models;

namespace RazorLearning.Pages;

public class StudentsModel : PageModel
{
    public List<Student> Students { get; set; } = new();

    public void OnGet()
    {
        Students = new List<Student>
        {
            new Student
            {
                Id = 1,
                Name = "John",
                Course = "Computer Science"
            },
            new Student
            {
                Id = 2,
                Name = "Mary",
                Course = "Engineering"
            },
            new Student
            {
                Id = 3,
                Name = "Daniel",
                Course = "Mathematics"
            }
        };
    }
}