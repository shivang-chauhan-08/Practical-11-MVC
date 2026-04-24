using CRUD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CRUD.Controllers
{
    public class PartialPersonController : Controller
    {
        public static List<Person> personList = new List<Person>();
        public static int nextId = 1;

        // CRUD (R -> Read)
        public ActionResult Index()
        {
            return View(personList);
        }

        // CRUD (C -> Create)
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(Person person)
        {
            person.Id = nextId++;
            personList.Add(person);
            return RedirectToAction("Index", "PartialPerson");
        }

        // CRUD (U -> Update)
        public ActionResult Update(int id)
        {
            var person = personList.FirstOrDefault(x => x.Id == id);
            return View(person);
        }
        [HttpPost]
        public ActionResult Update(Person updatePerson)
        {
            var person = personList.FirstOrDefault(x => x.Id == updatePerson.Id);

            if (person != null)
            {
                person.Id = updatePerson.Id;
                person.Name = updatePerson.Name;
                person.DOB = updatePerson.DOB;
                person.Address = updatePerson.Address;
            }

            return RedirectToAction("Index", "PartialPerson");
        }

        // CRUD (D -> Delete)
        public ActionResult Delete(int id)
        {
            var person = personList.FirstOrDefault(x => x.Id == id);
            return View(person);
        }
        [HttpPost]
        public ActionResult Delete(Person updatePerson)
        {
            var person = personList.FirstOrDefault(x => x.Id == updatePerson.Id);

            if (person != null)
            {
                personList.Remove(person);
            }

            return RedirectToAction("Index", "PartialPerson");
        }
    }
}