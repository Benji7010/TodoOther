using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoLib
{
    public interface ITodo
    {
        public string Name { get; }
        public string Description { get; }
        public DateTime DueDate { get; }
        public string Status { get; }
    }
    public class Todo : ITodo
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; }
        public Todo(string name, string description, DateTime dueDate)
            : this(name, description, dueDate, "Incomplete") { }
        private Todo(string name, string description, DateTime dueDate, string status)
        {
            Name = name;
            Description = description;
            DueDate = dueDate;
            Status = status;
        }
    }
}
