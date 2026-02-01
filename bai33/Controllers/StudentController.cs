using bai33.Models;
using Microsoft.AspNetCore.Mvc;

namespace bai33.Controllers
{
    public class StudentController : Controller
    {
        private static List<Student> listStudents = new List<Student>();
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ShowKQ(Student sv)
        {
            // Lưu sinh viên mới vào danh sách
            listStudents.Add(sv);

            // Đếm số lượng sinh viên cùng ngành
            int soLuongCungNganh = listStudents.Count(s => s.ChuyenNganh == sv.ChuyenNganh);

            // Truyền số lượng sang View thông qua ViewBag
            ViewBag.SoLuongCungNganh = soLuongCungNganh;

            return View(sv);
        }
    }

    }
