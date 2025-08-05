using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Task.Models;

namespace Task.Services
{
    public class TaskService
    {
        private static List<TaskModel> tasks = new List<TaskModel>();
        private static int currentId = 1;

        public List<TaskModel> GetAllTasks()
        {
            return tasks;
        }

        public void addTask(TaskModel task)
        {
            task.Id = currentId++;
            tasks.Add(task);
        }

        public void changeStateTask(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.IsCompleted = !task.IsCompleted;
            }
        }

        public TaskModel GetTaskById(int id)
        {
            return tasks.FirstOrDefault(t => t.Id == id);
        }

    }
}