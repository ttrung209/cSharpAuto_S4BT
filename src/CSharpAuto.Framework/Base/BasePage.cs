using System.Text.RegularExpressions;
using CSharpAuto.Framework.Config;
using Microsoft.Playwright;

namespace CSharpAuto.Framework.Base;

public abstract class BasePage
{
    protected IPage Page { get; }
    protected TestSettings Settings { get; }

    protected BasePage(IPage page, TestSettings? settings = null)
    {
        Page = page ?? throw new ArgumentNullException(nameof(page));
        Settings = settings ?? ConfigManager.Settings;
    }

    public async Task NavigateAsync(string pathOrUrl = "/")
    {
        await Page.GotoAsync(pathOrUrl, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded
        });
    }

    public Task<string> GetTitleAsync() => Page.TitleAsync();

    public string CurrentUrl => Page.Url;

    // --- Core Interaction Helpers ---

    protected Task ClickAsync(ILocator locator) => locator.ClickAsync();

    protected Task FillAsync(ILocator locator, string value) => locator.FillAsync(value);

    protected Task SelectOptionAsync(ILocator locator, string value) => locator.SelectOptionAsync(value);

    protected Task HoverAsync(ILocator locator) => locator.HoverAsync();

    protected Task PressKeyAsync(ILocator locator, string key) => locator.PressAsync(key);

    protected Task CheckAsync(ILocator locator) => locator.CheckAsync();

    protected Task<string> GetTextAsync(ILocator locator) => locator.InnerTextAsync();

    protected Task<bool> IsVisibleAsync(ILocator locator) => locator.IsVisibleAsync();

    protected Task WaitForVisibleAsync(ILocator locator) =>
        locator.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });

    protected Task WaitForHiddenAsync(ILocator locator) =>
        locator.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Hidden });

    protected Task WaitForUrlAsync(Regex urlPattern) =>
        Page.WaitForURLAsync(urlPattern);

    // --- Web-First Auto-Retrying Assertions ---

    public Task ExpectVisibleAsync(ILocator locator) =>
        Assertions.Expect(locator).ToBeVisibleAsync();

    public Task ExpectHiddenAsync(ILocator locator) =>
        Assertions.Expect(locator).ToBeHiddenAsync();

    public Task ExpectTextAsync(ILocator locator, string expectedText) =>
        Assertions.Expect(locator).ToHaveTextAsync(expectedText);

    public Task ExpectContainsTextAsync(ILocator locator, string expectedSubstring) =>
        Assertions.Expect(locator).ToContainTextAsync(expectedSubstring);

    public Task ExpectUrlAsync(Regex urlPattern) =>
        Assertions.Expect(Page).ToHaveURLAsync(urlPattern);

    public Task ExpectCountAsync(ILocator locator, int expectedCount) =>
        Assertions.Expect(locator).ToHaveCountAsync(expectedCount);
}
