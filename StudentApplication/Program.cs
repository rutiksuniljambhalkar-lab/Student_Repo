using StudentApplication.Models;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSqlServer<StudentContext>("Data Source=.\\sqlexpress;Initial Catalog=Student;Integrated Security=True;Trust Server Certificate=True");
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();



//what is repository pattern how to implement
// can repository pattern  implement abstraction
//what is unit of work pattern
//what is monolithic architecture
//is web api example of monolithic architecture
// c# 12 features
//