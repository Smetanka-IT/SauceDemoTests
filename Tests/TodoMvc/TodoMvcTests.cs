namespace SauceDemoTests.Tests.TodoMvc;

public class TodoMvcTests : TodoMvcBaseTests
{
    private readonly string _todoItem = "Buy groceries";

    [Test]
    public async Task Should_Add_Todo_Item()
    {
        await _todoMvcPage.AddTodoItemAsync(_todoItem);
        await Expect(_todoMvcPage.TodoItems).ToHaveTextAsync(_todoItem);
        await Expect(_todoMvcPage.ItemsLeftCount).ToHaveTextAsync("1 item left");
    }

    [Test]
    public async Task Should_Mark_Todo_Item_As_Completed()
    {
        await _todoMvcPage.AddTodoItemAsync(_todoItem);
        await _todoMvcPage.CompleteTodoItemAsync(_todoItem);
        await Expect(_todoMvcPage.CompletedTodoItems).ToHaveTextAsync(_todoItem);
    }

    [Test]
    public async Task Should_Delete_Todo_Item()
    {
        await _todoMvcPage.AddTodoItemAsync(_todoItem);
        await Expect(_todoMvcPage.TodoItems).ToHaveCountAsync(1);

        // The Delete button is only visible while hovering the todo item, so hover first.
        await _todoMvcPage.HoverOverTodoItemAsync(_todoItem);
        await Expect(_todoMvcPage.DeleteTodoButton(_todoItem)).ToBeVisibleAsync();

        await _todoMvcPage.DeleteTodoItemAsync(_todoItem);
        await Expect(_todoMvcPage.TodoItems).ToHaveCountAsync(0);
    }
}
