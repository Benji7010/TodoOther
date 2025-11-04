using ResultLib;
using TodoLib;

namespace TodoTests
{
    [TestClass]
    public sealed class TodoTests
    {
        [TestMethod]
        public async Task Create()
        {
            //Setup
            IAddTodo add = new TodoList();
            //Process
            IResult res = await add.AddTodo(new Todo("first", "the first one", new DateTime(2025, 12, 25).ToUniversalTime()));
            //Assert
            Assert.IsTrue(res.IsOk());
        }
        [TestMethod]
        public async Task Read()
        {
            //Setup
            DummyTodo dumb = new DummyTodo();
            ITodo todo = new Todo("first", "the first one", new DateTime(2025, 12, 25).ToUniversalTime());
            //Process
            IResult res = await dumb.AddTodo(todo);
            Assert.IsTrue(res.IsOk());
            ITodo readTodo = await dumb.GetTodo(dumb.LatestAdd);
            //Assert
            Assert.AreEqual(todo, readTodo);
        }
        [TestMethod]
        public async Task Update()
        {
            //Setup
            DummyTodo dumb = new DummyTodo();
            ITodo todo = new Todo("first", "the first one", new DateTime(2025, 12, 25).ToUniversalTime());
            ITodo todoUpdate = new Todo("first", "the first one updated!", new DateTime(2025, 12, 25).ToUniversalTime());
            IResult res = await dumb.AddTodo(todo);
            Assert.IsTrue(res.IsOk());
            //Process
            IResult res2 = await dumb.UpdateTodo(dumb.LatestAdd, todoUpdate);
            //Assert
            Assert.AreEqual(todoUpdate, await dumb.GetTodo(dumb.LatestAdd));
        }
        [TestMethod]
        public async Task Delete()
        {
            //Setup
            DummyTodo dumb = new DummyTodo();
            ITodo todo = new Todo("first", "the first one", new DateTime(2025, 12, 25).ToUniversalTime());
            IResult res = await dumb.AddTodo(todo);
            Assert.IsTrue(res.IsOk());
            //Process
            IResult res2 = await dumb.RemoveTodo(dumb.LatestAdd);
            //Assert
            Assert.IsTrue(res2.IsOk());
        }

    }

    internal class DummyTodo : TodoList
    {
        internal Guid LatestAdd { 
            get
            {
                return Dict.First().Key;
            }
        }
    }
}
