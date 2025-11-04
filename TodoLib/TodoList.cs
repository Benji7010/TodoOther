using ResultLib;

namespace TodoLib
{
    public interface IAddTodo
    {
        public Task<IResult> AddTodo(ITodo todo);
    }
    public interface IGetTodo
    {
        public Task<ITodo> GetTodo(Guid id);
    }
    public interface IUpdateTodo
    {
        public Task<IResult> UpdateTodo(Guid id, ITodo todo);
    }
    public interface IRemoveTodo
    {
        public Task<IResult> RemoveTodo(Guid id);
    }
    public interface ITodoCRUD : IAddTodo, IGetTodo, IUpdateTodo, IRemoveTodo
    {
        
    }

    public class TodoList : ITodoCRUD
    {
        protected Dictionary<Guid,  ITodo> Dict { get; set; } = new Dictionary<Guid, ITodo>();
        public async Task<IResult> AddTodo(ITodo todo)
        {
            await Task.CompletedTask;
            if (VerifyTodo(todo).IsOk())
                Dict.Add(Guid.NewGuid(), todo);
            return VerifyTodo(todo);
        }
        public async Task<IResult> RemoveTodo(Guid id)
        {
            await Task.CompletedTask;
            if (Dict.Remove(id))
            {
                return Result.Ok();
            }
            return Result.Err("Failed to remove");
            //Possible Result.
        }
        public async Task<ITodo> GetTodo(Guid id)
        {
            await Task.CompletedTask;
            return Dict[id];
        }
        public async Task<IResult> UpdateTodo(Guid id, ITodo todo)
        {
            await Task.CompletedTask;
            if (VerifyTodo(todo).IsOk())
            {
                Dict[id] = todo;
            }
            return VerifyTodo(todo);
        }

        private IResult VerifyTodo(ITodo todo)
        {
            if(string.IsNullOrWhiteSpace(todo.Name))
            {
                return Result.Err("No name.");
            }
            if (string.IsNullOrWhiteSpace(todo.Description))
            {
                return Result.Err("No description.");
            }
            if (string.IsNullOrWhiteSpace(todo.Status))
            {
                return Result.Err("No status.");
            }
            return Result.Ok();
        }
    }
}
