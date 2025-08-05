using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Task.Models
{
    public class TaskModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime creationDate { get; set; } = DateTime.Now;
        public bool IsCompleted { get; set; } = false;
    }

}