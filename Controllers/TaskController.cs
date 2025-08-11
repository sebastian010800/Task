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
            if (Session["UserEmail"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            var tasks = _taskService.GetAllTasks();
            return View(tasks);
        }

        public ActionResult Create()
        {
            return View("Form", new TaskModel()); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TaskModel task)
        {
            if (ModelState.IsValid)
            {
                _taskService.addTask(task);
                return RedirectToAction("Index");
            }
            return View("Form", task); 
        }

        public ActionResult Edit(int id)
        {
            var task = _taskService.GetTaskById(id);
            if (task == null)
                return HttpNotFound();

            return View("Form", task); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(TaskModel model)
        {
            if (ModelState.IsValid)
            {
                _taskService.EditTask(model);
                return RedirectToAction("Index");
            }
            return View("Form", model);
        }

        public ActionResult editStateTask(int id)
        {
            _taskService.changeStateTask(id);
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var task = _taskService.GetTaskById(id);
            if (task == null)
                return HttpNotFound();

            _taskService.DeleteTask(id);
            return RedirectToAction("Index");
        }
    }
}
