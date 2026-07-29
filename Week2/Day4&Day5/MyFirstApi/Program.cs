// ----------------- Day 5 Program.cs -------------
using MyFirstApi.Data;
using MyFirstApi.Middleware;
using MyFirstApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<
    ITaskSummaryService,
    TaskSummaryService
>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "MyFirstApi v1"
        );
    });
}


// app.UseHttpsRedirection();
// app.UseMiddleware<RequestLoggingMiddleware>();

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseHttpsRedirection();

app.MapControllers();

app.MapGet("/minimal/tasks", () =>
{
    var result = TaskStore.Tasks
        .Select((task, index) => new
        {
            Id = index + 1,
            Title=task.GetTitle(),
            IsCompleted=task.GetIsCompleted()
        })
        .ToList();

    return Results.Ok(result);
});

app.MapGet("/minimal/tasks/{id:int}", (int id) =>
{
    if (id < 1 || id > TaskStore.Tasks.Count)
    {
        return Results.NotFound(new
        {
            Message = $"Task with ID {id} was not found."
        });
    }

    var task = TaskStore.Tasks[id - 1];

    return Results.Ok(new
    {
        Id = id,
        Title=task.GetTitle(),
        IsCompleted=task.GetIsCompleted()
    });
});

app.Run();








// ----------------- Day 4 Program.cs -------------
// using MyFirstApi.Data;

// var builder = WebApplication.CreateBuilder(args);

// builder.Services.AddOpenApi();
// builder.Services.AddControllers();
// var app = builder.Build();

// if (app.Environment.IsDevelopment())
// {
//     app.MapOpenApi();
//      app.UseSwaggerUI(options =>
//     {
//         options.SwaggerEndpoint("/openapi/v1.json", "API v1");
//     });
// }

// app.UseHttpsRedirection();
// app.MapControllers();
// app.MapGet("/minimal/tasks", () =>{
//      var result=TaskStore.Tasks.Select((task,index)=>
//         new{
//             Id=index+1,
//             Title=task.GetTitle(),
//             IsCompleted=task.GetIsCompleted()})
//             .ToList();
//             return Results.Ok(result);
// });

// app.MapGet("/minimal/tasks/{id:int}",(int id) =>
// {
//     if (id < 1 || id > TaskStore.Tasks.Count)
//         {
//             return Results.NotFound(new{Message=$"task with id { id} was not found"});
//         }
//         var task = TaskStore.Tasks[id-1];
//         return Results.Ok(new {Id=id,Title=task.GetTitle(),IsCompleted=task.GetIsCompleted()});
// });
// app.Run();

