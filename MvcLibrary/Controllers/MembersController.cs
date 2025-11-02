using Microsoft.AspNetCore.Mvc;
using MvcLibrary.Models;

namespace MvcLibrary.Controllers
{
    public class MembersController : Controller
    {
        public static List<Member>_members = new List<Member>()
        {
            new Member{Id = 1 , FullName = "Seyed AliAsghar Hosseiny"},
            new Member{Id = 2 , FullName = "Reza Alipour"}
        };
        public IActionResult Index()
        {
            return View(_members);
        }
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(Member member)
        {
            member.Id = _members.Count + 1;
            _members.Add(member);
            return RedirectToAction("Index");
        }
    }
}
