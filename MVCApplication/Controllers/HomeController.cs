using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCApplication.Models;


namespace MVCApplication.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }
        private readonly ApplicationDbContext _db = new ApplicationDbContext();

        [HttpGet]
        public JsonResult GetPeople()
        {
            var list = _db.People.Select(p => new
            {
                p.Id,
                p.Name,
                p.Email,
                p.Mobile,
                p.Address,
                p.Gender,
                State = p.State != null ? p.State.Name : string.Empty,
                Hobbies = p.Hobbies
            }).ToList();
            return Json(new { data = list }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetPerson(int id)
        {
            var p = _db.People.Select(x => new
            {
                x.Id,
                x.Name,
                x.Email,
                x.Mobile,
                x.Address,
                x.Gender,
                State = x.State != null ? x.State.Name : string.Empty,
                x.Hobbies
            }).FirstOrDefault(x => x.Id == id);
            return Json(new { success = p != null, data = p }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult Save(PersonDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToArray();
                return Json(new { success = false, errors });
            }

            try
            {
                var state = _db.States.Find(dto.StateId);
                var person = new Person
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Mobile = dto.Mobile,
                    Address = dto.Address,
                    Gender = dto.Gender,
                    State = state,
                    Hobbies = string.Join(",", dto.Hobbies ?? new string[] { })
                };
                // correct the error in the code below

                _db.People.Add(person);
                _db.SaveChanges(); // what is the error in this line? it should be _db.SaveChanges() instead of _db.SaveChanges;
                return Json(new { success = true, data = person });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, errors = new[] { ex.Message } });
            }
        }

        [HttpPost]
        public JsonResult Update(PersonUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToArray();
                return Json(new { success = false, errors });
            }

            var person = _db.People.Find(dto.Id);
            if (person == null) return Json(new { success = false, errors = new[] { "Not found" } });

            var state = _db.States.Find(dto.StateId);
            person.Name = dto.Name;
            person.Email = dto.Email;
            person.Mobile = dto.Mobile;
            person.Address = dto.Address;
            person.Gender = dto.Gender;
            person.State = state;
            person.Hobbies = string.Join(",", dto.Hobbies ?? new string[] { });
            _db.SaveChanges();
            return Json(new { success = true });
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            var person = _db.People.Find(id);
            if (person == null) return Json(new { success = false, message = "Not found" });
            _db.People.Remove(person);
            _db.SaveChanges();
            return Json(new { success = true });
        }

        [HttpGet]
        public JsonResult StatesAutocomplete(string term)
        {
            var items = _db.States
                .Where(s => s.Name.Contains(term))
                .Select(s => new { id = s.Id, label = s.Name, value = s.Name })
                .Take(20)
                .ToList();
            return Json(items, JsonRequestBehavior.AllowGet);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}