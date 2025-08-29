using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MyApp.Models;
using CRUD_Database.DBOperation;

namespace CRUDMVCProject.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        EmployeeRepository employeeRepository = null;
        public HomeController()
        {
            employeeRepository = new EmployeeRepository();
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(EmployeeModels model)
        {
            if (ModelState.IsValid)
            {
                int id = employeeRepository.AddEmployee(model);
                if (id > 0)
                {
                    ModelState.Clear();
                    ViewBag.Issuccess = "Data Added";
                }
            }
            return View();
        }

        public ActionResult GetAllRecord()
        {
            var result = employeeRepository.GetAllEmployees();
            return View(result);
        }

        public ActionResult Details(int id)
        {
            var employee = employeeRepository.GetEmployees(id);
            return View(employee);
        }


        public ActionResult Edit(int id)
        {
            var employee = employeeRepository.GetEmployees(id);
            return View(employee);
        }
        [HttpPost]
        public ActionResult Edit(EmployeeModels model)
        {
            if (ModelState.IsValid)
            {
                employeeRepository.UpdateEmployee(model.Id, model);
                return RedirectToAction("GetAllRecord");
            }
            return View();
        }

        [HttpPost]
       public ActionResult Delete(int id)
        {
            employeeRepository.DeleteEmployee(id);

            return RedirectToAction("GetAllRecord");


        }
       
    }
}