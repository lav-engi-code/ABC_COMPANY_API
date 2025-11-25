using ABC_COMPANY_API.ABC_Services;
using ABC_COMPANY_API.Modals;
//using ABC_COMPANY_API.Test;
using Microsoft.AspNetCore.Mvc;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration) // reads your appsettings.json
    .Enrich.FromLogContext()
    .CreateLogger();

//builder.Host.UseSerilog((hostingcontext, loggerconfig) =>
//{
//    loggerconfig.ReadFrom.Configuration(hostingcontext.Configuration);
//});

builder.Host.UseSerilog();


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<Employee_Services>();
builder.Services.AddSingleton<Employee_Services>();
builder.Services.AddSingleton<UserServices>();



builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor",
        policy =>
        {
            policy.WithOrigins("https://localhost:7051")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});
var app = builder.Build();

//app.Logger.LogInformation(0, "This is of ABC COMPANY API");


//app.UseMiddleware<Middle_wares>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

//app.UseSerilogRequestLogging();

app.MapPost("/employee", ([FromBody] Employee_Data Eda, Employee_Services tsk) =>
{
    tsk.AddEmployeeMethod(Eda);
    return Results.Ok("Employee added successfully");
});

app.MapGet("/employeess", (Employee_Services es) =>
{
    return es.GetEmployeeMethod();
});
app.MapGet("/user", (UserServices es) =>
{
    return es.CheckUserMethod();
});

app.MapGet("/employee/{employeeid}", (int employeeid, Employee_Services configure) =>
{
    return configure.GetEmployeeById(employeeid);
});


app.MapPut("/employee", ([FromBody] Employee_Data stdss, Employee_Services thh) =>
{
    thh.UpdateEmployeeMethod(stdss);
    return Results.Ok("Employee Changed successfully");
});

app.MapPut("/employee/{employeeId}",(int employeeId, Employee_Data s, Employee_Services configure) =>
{
    if (employeeId != s.employee_Id)
    {
        return Results.BadRequest("Id in route and body must match.");
    }
    configure.UpdateEmployeeMethodById(s);
    return Results.Ok("Student Updated with Id from Body");
});


app.MapDelete("/employee/{id}", (int id, Employee_Services thh) =>
{
    thh.DeleteEmployeeMethod(id);
    return Results.Ok("Employee Deleted successfully");
});

app.MapPost("/fileupload", async (File64Data data) =>
{
    var bytes = Convert.FromBase64String(data.File64base);
    var fileStream = new FileStream("C:/FileUploads/" + data.FileName, FileMode.Create);
    await fileStream.WriteAsync(bytes);
    fileStream.Close();
    return Results.Ok(new { saved = true });
});

app.UseCors("AllowBlazor");
app.Run();