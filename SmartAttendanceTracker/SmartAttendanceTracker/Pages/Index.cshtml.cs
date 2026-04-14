using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartAttendanceTracker.Models;

namespace SmartAttendanceTracker.Pages
{
    public class IndexModel : PageModel
    {
        // Static in-memory storage shared across requests
        private static List<Student> _students = new List<Student>();
        private static int _idCounter = 1;

        // Non-static list for UI binding
        public List<Student> Students { get; set; } = new List<Student>();

        [BindProperty]
        public string? NewStudentName { get; set; }

        public string? ErrorMessage { get; set; }

        // Summary properties
        public int TotalStudents => Students.Count;
        public int TotalPresent => Students.Count(s => s.IsPresent);
        public int TotalAbsent => Students.Count(s => !s.IsPresent);

        public void OnGet()
        {
            Students = new List<Student>(_students);
        }

        // Handler: Add a new student
        public IActionResult OnPostAdd()
        {
            Students = new List<Student>(_students);

            if (string.IsNullOrWhiteSpace(NewStudentName))
            {
                ErrorMessage = "Student name cannot be empty. Please enter a valid name.";
                return Page();
            }

            var student = new Student
            {
                Id = _idCounter++,
                Name = NewStudentName.Trim(),
                IsPresent = false
            };

            _students.Add(student);
            return RedirectToPage();
        }

        // Handler: Mark a student as Present
        public IActionResult OnPostMarkPresent(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                student.IsPresent = true;
            }
            return RedirectToPage();
        }

        // Handler: Mark a student as Absent
        public IActionResult OnPostMarkAbsent(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                student.IsPresent = false;
            }
            return RedirectToPage();
        }
    }
}
