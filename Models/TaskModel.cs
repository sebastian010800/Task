using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Task.Models
{
    public class TaskModel
    {
        public int id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public DateTime creationDate { get; set; } = DateTime.Now;
        public bool isCompleted { get; set; } = false;
        public DateTime? completedAt { get; set; }
    }
}