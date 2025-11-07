var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Configure hot reload for better development experience
if (builder.Environment.IsDevelopment())
{
    builder.Services.Configure<HostOptions>(options =>
    {
        options.ServicesStartConcurrently = true;
        options.ServicesStopConcurrently = true;
    });
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
    
    // Enable detailed errors for hot reload
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

app.MapGet("/hello", () =>
{
    return "hello world";
})
.WithName("GetHelloWorld");

app.Run();
