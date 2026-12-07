using Api.Tests.Infrastructure;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Api.Tests.Customer;

public sealed class CustomersApiTests
{
    private const string CustomersPath = "/api/customers";

    [Fact]
    public async Task Create_ListAndDeleteCustomer()
    {
        await using var host = new ApiTestHost();
        using var client = host.CreateClient();
        var request = CustomerRequest("CR-001");

        using var created = await client.PostAsJsonAsync(CustomersPath, request);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var customer = await created.Content.ReadFromJsonAsync<JsonElement>();
        var id = customer.GetProperty("id").GetGuid();
        var location = Assert.IsAssignableFrom<Uri>(created.Headers.Location);
        Assert.Equal($"{CustomersPath}/{id}", location.AbsolutePath);

        var list = await client.GetFromJsonAsync<JsonElement>(CustomersPath);
        var saved = Assert.Single(list.GetProperty("customerList").EnumerateArray());
        Assert.Equal(id, saved.GetProperty("id").GetGuid());
        Assert.Equal("Anne", saved.GetProperty("name").GetString());
        Assert.Equal("4915112345678", saved.GetProperty("phone").GetString());
        Assert.Equal("CR-001", saved.GetProperty("creditNumber").GetString());
        Assert.Equal(123.45m, saved.GetProperty("amount").GetDecimal());
        Assert.Equal("2027-01-15", saved.GetProperty("dueDate").GetString());

        using var deleted = await client.DeleteAsync(location);
        using var missing = await client.DeleteAsync(location);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        var emptyList = await client.GetFromJsonAsync<JsonElement>(CustomersPath);
        Assert.Empty(emptyList.GetProperty("customerList").EnumerateArray());
    }

    [Fact]
    public async Task Create_ReturnsConflictForDuplicateCreditNumber()
    {
        await using var host = new ApiTestHost();
        using var client = host.CreateClient();
        var request = CustomerRequest("CR-001");

        using var created = await client.PostAsJsonAsync(CustomersPath, request);
        using var duplicate = await client.PostAsJsonAsync(CustomersPath, request);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
    }

    [Theory]
    [InlineData("", "4915112345678", "CR-001", "name")]
    [InlineData("Anne", "+4915112345678", "CR-001", "phone")]
    [InlineData("Anne", "4915112345678", "", "creditNumber")]
    public async Task Create_RejectsInvalidFields(string name, string phone, string creditNumber, string expectedField)
    {
        await using var host = new ApiTestHost();
        using var client = host.CreateClient();

        using var response = await client.PostAsJsonAsync(CustomersPath, new
        {
            name,
            phone,
            creditNumber,
            amount = 123.45m,
            dueDate = new DateOnly(2027, 1, 15),
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Contains(problem.GetProperty("errors").EnumerateObject(), error =>
            error.Name == expectedField || error.Name == $"$.{expectedField}");
    }

    [Fact]
    public async Task Create_RejectsMalformedJson()
    {
        await using var host = new ApiTestHost();
        using var client = host.CreateClient();
        using var request = new StringContent("{", Encoding.UTF8, "application/json");

        using var response = await client.PostAsync(CustomersPath, request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Delete_RejectsInvalidIdentifier()
    {
        await using var host = new ApiTestHost();
        using var client = host.CreateClient();

        using var response = await client.DeleteAsync($"{CustomersPath}/invalid-id");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static object CustomerRequest(string creditNumber) => new
    {
        name = "Anne",
        phone = "4915112345678",
        creditNumber,
        amount = 123.45m,
        dueDate = new DateOnly(2027, 1, 15),
    };
}
