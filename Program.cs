using System.ComponentModel.DataAnnotations;
using UserManagementApi.Middleware;
using UserManagementApi.Models;
using UserManagementApi.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<UserStore>();

var app = builder.Build();
app.UseMiddleware<RequestLoggingMiddleware>();

app.MapGet("/users", (UserStore users) => Results.Ok(users.GetAll()));

app.MapGet("/users/{id:guid}", (Guid id, UserStore users) =>
    users.Get(id) is { } user ? Results.Ok(user) : Results.NotFound());

app.MapPost("/users", (UserRequest request, UserStore users) =>
{
    var errors = Validate(request);
    if (errors.Count > 0) return Results.ValidationProblem(errors);
    var user = users.TryCreate(request.Name.Trim(), request.Email.Trim());
    if (user is null)
        return Results.Conflict(new { error = "A user with this email already exists." });

    return Results.Created($"/users/{user.Id}", user);
});

app.MapPut("/users/{id:guid}", (Guid id, UserRequest request, UserStore users) =>
{
    var errors = Validate(request);
    if (errors.Count > 0) return Results.ValidationProblem(errors);

    var updated = users.Update(id, request.Name.Trim(), request.Email.Trim());
    return updated switch
    {
        UpdateResult.NotFound => Results.NotFound(),
        UpdateResult.EmailConflict => Results.Conflict(new { error = "A user with this email already exists." }),
        _ => Results.Ok(users.Get(id))
    };
});

app.MapDelete("/users/{id:guid}", (Guid id, UserStore users) =>
    users.Delete(id) ? Results.NoContent() : Results.NotFound());

app.Run();

static Dictionary<string, string[]> Validate(UserRequest request)
{
    var normalized = new UserRequest
    {
        Name = request.Name?.Trim() ?? "",
        Email = request.Email?.Trim() ?? ""
    };
    var results = new List<ValidationResult>();
    Validator.TryValidateObject(normalized, new ValidationContext(normalized), results, validateAllProperties: true);
    return results
        .SelectMany(result => (result.MemberNames.DefaultIfEmpty("request"))
            .Select(member => (member, message: result.ErrorMessage ?? "Invalid value.")))
        .GroupBy(item => item.member)
        .ToDictionary(group => group.Key, group => group.Select(item => item.message).ToArray());
}

