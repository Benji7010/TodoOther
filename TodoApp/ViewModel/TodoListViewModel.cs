using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using TodoLib;
using ResultLib;

namespace TodoApp.ViewModel
{
    class TodoListViewModel : INotifyPropertyChanged
    {
        ITodoCRUD list;
        public event PropertyChangedEventHandler? PropertyChanged;

        public TodoListViewModel()
        {
            list = new TodoList();
        }

        public string Create(string name, string desc, DateTime dateTime)
        {
            //I don't have a service yet so I needed to run it synchronously.
            //I know I should go back and try to understand the code later.
            //Most likely when it's important to not mess up and break everything.
            IResult res = Task.Run(() => list.AddTodo(new Todo(name, desc, dateTime))).GetAwaiter().GetResult();
            if (res.IsOk())
            {
                return "Successfuly created Todo!";
            }
            else
            {
                return res.Error;
            }
        }
    }
}
