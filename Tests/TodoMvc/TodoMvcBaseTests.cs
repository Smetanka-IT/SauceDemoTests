using SauceDemoTests.Pages.TodoMvc;

namespace SauceDemoTests.Tests.TodoMvc;

public class TodoMvcBaseTests : PlaywrightTestBase
{
    protected TodoMvcPage _todoMvcPage;

    [SetUp]
    public Task Setup()
    {
        _todoMvcPage = new TodoMvcPage(Page);
        return _todoMvcPage.NavigateAsync();
    }
}
