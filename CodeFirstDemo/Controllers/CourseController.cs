using CodeFirstDemo.Data;
using CodeFirstDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeFirstDemo.Controllers
{
    public class CourseController : Controller
    {
        private readonly ApplicationDbContext context;

        public CourseController(ApplicationDbContext context)
        {
            this.context = context;
        }

        public IActionResult Index()
        {
            var courses=context.Courses.ToList();
            return View(courses);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Course course)
        {
            if(ModelState.IsValid)
            {
                context.Courses.Add(course);
                context.SaveChanges();
                TempData["Message"] = "Course Successfully Added...";
                return RedirectToAction("Index");
            }
            return View(course);
        }
        public IActionResult Details(int? Id)
        {
            if(Id!=null)
            {
                var course=context.Courses.FirstOrDefault(x => x.Id == Id);
                if(course!=null)
                {
                    return View(course);
                }
                else
                {
                    TempData["Message"] = "Invalid Course Id....";
                }
            }
            else
            {
                TempData["Message"] = "Please Provide Id To View Details...";
            }
            
           
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int? Id)
        {
            if (Id != null)
            {
                var course = context.Courses.FirstOrDefault(x => x.Id == Id);
                if (course != null)
                {
                    return View(course);
                }
                else
                {
                    TempData["Message"] = "Invalid Course Id....";
                }
            }
            else
            {
                TempData["Message"] = "Please Provide Id To Edit Details...";
            }


            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Edit(Course course)
        {
            if(ModelState.IsValid)
            {
                context.Courses.Update(course);
                context.SaveChanges();
                TempData["Message"] = "Course Successfully Updated...";
                return RedirectToAction("Index");
            }
            return View(course);
        }
        public IActionResult Delete(int? Id)
        {
            if (Id != null)
            {
                var course = context.Courses.FirstOrDefault(x => x.Id == Id);
                if (course != null)
                {
                    return View(course);
                }
                else
                {
                    TempData["Message"] = "Invalid Course Id....";
                }
            }
            else
            {
                TempData["Message"] = "Please Provide Id To Delete Details...";
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Delete(Course course)
        {
            if (course != null)
            {
                context.Courses.Remove(course);
                context.SaveChanges();
                TempData["Message"] = "Course Successfully Deleted...";
                return RedirectToAction("Index");
            }
            TempData["Message"] = "Someting Went Wrong...";
            return RedirectToAction("Index");
        }
    }
}
