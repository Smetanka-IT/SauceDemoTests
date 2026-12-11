using Microsoft.Playwright;
using SauceDemoTests.Support;

namespace SauceDemoTests.Pages.TodoMvc;

public class TodoMvcPage
{
    private readonly IPage _page;

    public TodoMvcPage(IPage page) => _page = page;

    public ILocator NewTodoInput => _page.GetByPlaceholder("What needs to be done?");

    public ILocator TodoItems => _page.Locator("[data-testid='todo-item']");

    public ILocator ActiveFilterButton => _page.GetByRole(AriaRole.Link, new() { Name = "Active" });

    public ILocator CompletedFilterButton => _page.GetByRole(AriaRole.Link, new() { Name = "Completed" });

    public ILocator AllFilterButton => _page.GetByRole(AriaRole.Link, new() { Name = "All" });

    public ILocator CompletedTodoItems => _page.GetByRole(AriaRole.Listitem)
        .Filter(new() { Has = _page.GetByRole(AriaRole.Checkbox, new() { Checked = true }) });

    public ILocator ItemsLeftCount => _page.GetByTestId("todo-count");

    public ILocator TodoItem(string todoText) => TodoItems.Filter(new() { HasText = todoText });

    public ILocator DeleteTodoButton(string todoText) =>
        TodoItem(todoText).GetByRole(AriaRole.Button, new() { Name = "Delete" });

    public async Task NavigateAsync()
    {
        TestLog.Step("Opening TodoMVC page");
        await _page.GotoAsync("https://demo.playwright.dev/todomvc/#/");
    }

    public async Task AddTodoItemAsync(string todoText)
    {
        TestLog.Step($"Adding todo item '{todoText}'");
        await NewTodoInput.FillAsync(todoText);
        await NewTodoInput.PressAsync("Enter");
    }

    public async Task HoverOverTodoItemAsync(string todoText)
    {
        TestLog.Step($"Hovering over todo item '{todoText}'");
        await TodoItem(todoText).HoverAsync();
    }

    public async Task CompleteTodoItemAsync(string todoText)
    {
        TestLog.Step($"Marking todo item '{todoText}' as completed");
        await TodoItem(todoText).GetByRole(AriaRole.Checkbox).CheckAsync();
    }

    public async Task DeleteTodoItemAsync(string todoText)
    {
        TestLog.Step($"Clicking Delete for todo item '{todoText}'");
        await DeleteTodoButton(todoText).ClickAsync();
    }
}
