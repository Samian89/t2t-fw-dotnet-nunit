using Microsoft.Playwright;
using NUnit.Framework;
using Talk2Test.E2E.Support;

namespace Talk2Test.E2E.Tests;

[TestFixture]
[Category("Search")]
public class SearchTests : TestBase
{
    [SetUp]
    public async Task LogIn() => await LoginAsync();

    [Test]
    [Description("Searching for an existing project filters the results list.")]
    public async Task Search_FiltersResults()
    {
        await GotoAsync("/projects");

        var box = Page.GetByRole(AriaRole.Searchbox, new() { Name = "Search projects" });
        await box.FillAsync("Checkout");
        await box.PressAsync("Enter");

        var results = Page.GetByRole(AriaRole.Listitem);
        await Expect(results.First).ToContainTextAsync("Checkout");
        await Expect(results).Not.ToHaveCountAsync(0);
    }

    [Test]
    [Description("A query with no matches shows the empty state.")]
    public async Task Search_NoMatches_ShowsEmptyState()
    {
        await GotoAsync("/projects");

        var box = Page.GetByRole(AriaRole.Searchbox, new() { Name = "Search projects" });
        await box.FillAsync("zzz-no-such-project-zzz");
        await box.PressAsync("Enter");

        await Expect(Page.GetByText("No projects found")).ToBeVisibleAsync();
    }
}
