using System;
using System.Collections.Generic;
using System.Linq;
using Task.Models;

namespace Task.Services
{
    public class TaskService
    {
        private static List<TaskModel> tasks = new List<TaskModel>();
        private static int currentId = 1;


        public List<TaskModel> GetAllTasks()
        {
            if(tasks.Count == 0)
            {
                return null;
            }
            return tasks;
        }

        public void addTask(TaskModel task)
        {
            task.id = currentId++;
            tasks.Add(task);
        }

        public void changeStateTask(int id)
        {
            var task = tasks.FirstOrDefault(t => t.id == id);
            if (task != null)
            {
                task.isCompleted = !task.isCompleted;
                if (task.isCompleted)
                {
                    task.completedAt = DateTime.Now;
                }
            }
        }

        public TaskModel GetTaskById(int id)
        {
            return tasks.FirstOrDefault(t => t.id == id);
        }

        public void EditTask(TaskModel EditTask)
        {
            var task = tasks.FirstOrDefault(t => t.id == EditTask.id); 
            if (task != null) 
            {
                task.title = EditTask.title;
                task.description = EditTask.description;
            }
        }

        public void DeleteTask(int id)
        {
            var task = tasks.FirstOrDefault(t => t.id == id);
            if (task != null)
            {
                tasks.Remove(task);
            }
        }
    }
}