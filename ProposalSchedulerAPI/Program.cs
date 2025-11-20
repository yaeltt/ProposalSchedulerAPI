using Microsoft.EntityFrameworkCore;
using ProposalSchedulerAPI.BL;
using ProposalSchedulerAPI.Contracts;
using ProposalSchedulerAPI.DAL;
using ProposalSchedulerAPI.Data;
using ProposalSchedulerAPI.Services1;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// חיבור למסד הנתונים
builder.Services.AddScoped<ICustomerService, CustomersBL>();
builder.Services.AddScoped<IProposalService, PropsalsBL>();
builder.Services.AddScoped<CustomersDAL>();
builder.Services.AddScoped<PropsalsDAL>();
builder.Services.AddScoped<IinvitationService, invitationBL>();
builder.Services.AddScoped<invitationDAL>();
builder.Services.AddScoped<BaseDataBaseManager>(sp =>
    new BaseDataBaseManager("Server=(localdb)\\MSSQLLocalDB;Database=proposals;Trusted_Connection=True;TrustServerCertificate=True;"));

// הוספת CORS עם מדיניות כללית
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularLocalhost", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<EmailService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// CORS חייב להיות לפני Authorization ו־MapControllers
app.UseCors("AllowAngularLocalhost");

app.UseAuthorization();

app.MapControllers();

app.Run();
