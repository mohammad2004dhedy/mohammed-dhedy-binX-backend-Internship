using MyFirstApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
     app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "API v1");
    });
}

app.UseHttpsRedirection();
app.MapControllers();
app.MapGet("/minimal/tasks", () =>{
     var result=TaskStore.Tasks.Select((task,index)=>
        new{
            Id=index+1,
            Title=task.GetTitle(),
            IsCompleted=task.GetIsCompleted()})
            .ToList();
            return Results.Ok(result);
});

app.MapGet("/minimal/tasks/{id:int}",(int id) =>
{
    if (id < 1 || id > TaskStore.Tasks.Count)
        {
            return Results.NotFound(new{Message=$"task with id { id} was not found"});
        }
        var task = TaskStore.Tasks[id-1];
        return Results.Ok(new {Id=id,Title=task.GetTitle(),IsCompleted=task.GetIsCompleted()});
});
app.Run();

