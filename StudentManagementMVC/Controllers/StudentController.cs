using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using StudentManagementMVC.Data;
using StudentManagementMVC.Filters;
using StudentManagementMVC.Models;
using StudentManagementMVC.Services;

namespace StudentManagementMVC.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentServices studentService;
        private readonly ILogger<StudentController> logger;
        public StudentController(IStudentServices studentService, ILogger<StudentController> logger)
        {
            this.studentService = studentService;
            this.logger = logger;
        }
        [ServiceFilter(typeof(LogActionFilters))]
        public async Task<IActionResult> Index()
        {
            //logger.LogWarning("INDEX STARTED");
            var students =await studentService.GetAllAsync();
            //logger.LogWarning("INDEX FINISHED");
            return View(students);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
         return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Student student) { 
            if (!ModelState.IsValid) { 
            return View(student);
            }
           await  studentService.AddAsync(student);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit (int id)
        {
            var student =await studentService.GetByIdAsync(id);
            if (id == null)
            {
                return NotFound();
            }
            return View(student);

        }
        [HttpPost]
        public async Task<IActionResult> Edit(Student student) {
            if (!ModelState.IsValid) { 
            return View (student);
            }
            var existstudent =await studentService.GetByIdAsync(student.Id);
            if (existstudent == null)
            {
                return NotFound();
            }
         await studentService.UpdateAsync(student);
            return RedirectToAction("Index");
        
        }
        [HttpGet]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var student =await studentService.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpPost]
        [ActionName("Delete")]
        public  async Task<IActionResult> DeleteConfirm(int id)
        {

            bool Deleted =await studentService.DeleteAsync(id);
            if (!Deleted) {
                return NotFound();
            }
            return RedirectToAction("Index");
        }
       
       
    }
}
