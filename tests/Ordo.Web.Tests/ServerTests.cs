using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Ordo.Infrastructure.Tests;

namespace Ordo.Web.Tests;

public sealed class ServerTests : IAsyncLifetime
{
    private const string Password = "Str0ng!Passw0rd";
    private readonly TestDatabase _database = new();
    private WebApplicationFactory<Program> _factory = default!;

    public async Task InitializeAsync()
    {
        await _database.InitializeAsync();
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("ConnectionStrings:Ordo", _database.ConnectionString));
    }

    public async Task DisposeAsync()
    {
        await _factory.DisposeAsync();
        await _database.DisposeAsync();
    }

    private HttpClient Client() => _factory.CreateClient(new() { AllowAutoRedirect = false });

    private static async Task<Dictionary<string, string>> RegisterFormAsync(HttpClient client, string email)
    {
        var html = await client.GetStringAsync("/Account/Register");
        var form = Regex.Matches(html, "<input type=\"hidden\" name=\"([^\"]+)\" value=\"([^\"]*)\"")
            .ToDictionary(m => m.Groups[1].Value, m => WebUtility.HtmlDecode(m.Groups[2].Value));
        form["Input.Email"] = email;
        form["Input.Password"] = form["Input.Confirmation"] = Password;
        return form;
    }

    private static Task<HttpResponseMessage> PostRegisterAsync(HttpClient client, Dictionary<string, string> form) =>
        client.PostAsync("/Account/Register", new FormUrlEncodedContent(form));

    private async Task<int> UserCountAsync()
    {
        await using var db = _database.CreateDbContext();
        return await db.Users.CountAsync();
    }

    [Fact]
    public async Task Health_answers_200_without_login()
    {
        var response = await Client().GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/archived")]
    [InlineData("/projects/0193b2c4-0000-7000-8000-000000000000")]
    public async Task Pages_require_login(string path)
    {
        var response = await Client().GetAsync(path);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/Login", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task First_access_goes_to_registration_and_the_account_can_open_the_pages()
    {
        var client = Client();
        var login = await client.GetAsync("/Account/Login");
        Assert.Contains("Account/Register", login.Headers.Location?.ToString());

        var registered = await PostRegisterAsync(client, await RegisterFormAsync(client, "owner@ordo.test"));
        Assert.Equal(HttpStatusCode.Redirect, registered.StatusCode);

        var home = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, home.StatusCode);
        Assert.Contains("Atrasadas", WebUtility.HtmlDecode(await home.Content.ReadAsStringAsync()));
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/archived")).StatusCode);
    }

    [Fact]
    public async Task Registration_closes_after_the_first_account_even_for_an_already_loaded_form()
    {
        var late = Client();
        var lateForm = await RegisterFormAsync(late, "second@ordo.test");
        var first = Client();
        await PostRegisterAsync(first, await RegisterFormAsync(first, "first@ordo.test"));

        await PostRegisterAsync(late, lateForm);

        Assert.Equal(1, await UserCountAsync());
        Assert.DoesNotContain("name=\"Input.Email\"", await Client().GetStringAsync("/Account/Register"));
    }
}
