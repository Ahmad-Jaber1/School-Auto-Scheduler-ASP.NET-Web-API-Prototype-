using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Presentation.Action_Filtters;
using Repository;
using Repository.Interfaces;
using SchoolSchedule.Authntication;
using SchoolSchedule.Extensions;
using SchoolSchedule.Middlewears;
using Services;
using Services.Interfaces;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var config = builder.Configuration.GetConnectionString("ConnectionString");
builder.Services.AddMyDbContext(config);
builder.Services.AddScoped<IGradeRepository , GradeRepository>();
builder.Services.AddScoped<IServiceManager , ServiceManager>();
builder.Services.AddScoped<IRepositoryManager , RepositoryManager>();   
builder.Services.AddScoped<IGradeService, GradeService>();
builder.Services.AddScoped<ISubjectRepository , SubjectRepository>();   
builder.Services.AddScoped<ISubjectService , SubjectService>();
builder.Services.AddScoped<ITeacherRepository, TeacherRepository>();
builder.Services.AddScoped<ITeacherService, TeacherService>();
builder.Services.AddScoped<ISectionRepository , SectionRepository>();
builder.Services.AddScoped<ISectionService, SectionService>();  
builder.Services.AddScoped<ILessonsService , LessonsService>();
builder.Services.AddScoped<ILessonsRepository , LessonsRepository>();
builder.Services.AddScoped<IGenerateScheduleService, GenerateScheduleService>();
builder.Services.AddScoped<IScheduleRepository , ScheduleRepository>();



builder.Services.AddAutoMapper(typeof(Program));



//builder.Services.AddControllers().AddJsonOptions(options =>
//{
//  options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
//});



builder.Services.AddControllers(options=>options.Filters.Add<IsValidActionFiltter>());


var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();




app.UseMiddleware<CustomExceptionHandler>();


app.UseAuthorization();

app.MapControllers();

app.Run();
