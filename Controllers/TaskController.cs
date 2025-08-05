using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Task.Models; 
using Task.Services; 


namespace Task.Controllers
{
    public class TaskController : Controller
    {
        private static TaskService _taskService = new TaskService();

        public ActionResult Index()
        {
            var tasks = _taskService.GetAllTasks();
            return View(tasks);
        }

        // GET: Task/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Task/Create
        [HttpPost]
        public ActionResult Create(TaskModel task)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _taskService.addTask(task); 
                    return RedirectToAction("Index");
                }
                return View(task);
            }
            catch
            {
                Console.WriteLine("Error creating task");
                return View(task);
            }
        }

        public ActionResult editStateTask(int id)
        {
            _taskService.changeStateTask(id); 
            Console.WriteLine("Task state changed");
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Task/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Task/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
