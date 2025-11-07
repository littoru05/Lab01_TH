using Lab01_TH.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Lab01_TH.Controllers
{
    public class StudentController : Controller
    {
        private static List<Student> listStudents = new List<Student>()
        {
            new Student(){ Id=1, Name="Alice", Branch = Branch.IT, Gender = Gender.Female, IsRegular=true, Address="123 Main St", Email ="alice@mail.com"},
            new Student(){ Id=2, Name="Bob", Branch = Branch.BE, Gender = Gender.Female, IsRegular=false, Address="456 Oak St", Email ="bob@mail.com" },
            new Student(){ Id=3, Name="Charlie", Branch = Branch.CE, Gender = Gender.Male, IsRegular=true, Address="789 Pine St", Email ="char@mail.com" },
            new Student(){ Id=4, Name="David", Branch = Branch.EE, Gender = Gender.Male, IsRegular=false, Address="321 Maple St", Email ="david@mail.com" }
        };
        [HttpGet("/Admin/Student/List")]
        public IActionResult Index()
        {
            return View(listStudents);
        }
        [HttpGet("/Admin/Student/Add")]
        public IActionResult Create()
        {
            ViewBag.AllGenders = Enum.GetValues(typeof(Gender)).Cast<Gender>().ToList();
            ViewBag.AllBranches = new List<SelectListItem>()
            {
                new SelectListItem(){ Text="Information Technology", Value=Branch.IT.ToString() },
                new SelectListItem(){ Text="Bio Engineering", Value=Branch.BE.ToString() },
                new SelectListItem(){ Text="Civil Engineering", Value=Branch.CE.ToString() },
                new SelectListItem(){ Text="Electrical Engineering", Value=Branch.EE.ToString() }
            };
            return View("Create");
        }
        [HttpPost("/Admin/Student/Add")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student, IFormFile ImageFile)
        {
            if (ModelState.IsValid)
            {
                student.Id = listStudents.Any() ? listStudents.Last().Id + 1 : 1;
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                    if (!Directory.Exists(uploads))
                        Directory.CreateDirectory(uploads);
                    var extension = Path.GetExtension(ImageFile.FileName);
                    var fileName = $"{student.Id}_{Guid.NewGuid().ToString().Substring(0, 8)}{extension}";
                    var filePath = Path.Combine(uploads, fileName);
                    try
                    {
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            ImageFile.CopyTo(stream);
                        }
                        student.ImageFileName = fileName;
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", $"Lỗi khi lưu file: {ex.Message}");
                        ViewBag.AllGenders = Enum.GetValues(typeof(Gender)).Cast<Gender>().ToList();
                        ViewBag.AllBranches = new List<SelectListItem>()
                    {
                        new SelectListItem(){ Text="Information Technology", Value=Branch.IT.ToString() },
                        new SelectListItem(){ Text="Bio Engineering", Value=Branch.BE.ToString() },
                        new SelectListItem(){ Text="Civil Engineering", Value=Branch.CE.ToString() },
                        new SelectListItem(){ Text="Electrical Engineering", Value=Branch.EE.ToString() }
                    };
                        return View(student);
                    }
                }

                listStudents.Add(student);
                return Redirect("/Admin/Student/List");
            }
            return View(student);
        }
    }
}
