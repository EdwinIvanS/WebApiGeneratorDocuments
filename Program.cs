using generadorDocuments.Infraestructure.Models;
using generadorDocuments.Services;
using generadorDocuments.Services.contract;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<DatabaseOptions>(options =>
{
    options.SqlServerConnection = builder.Configuration.GetConnectionString("SqlServerConnection");
});

builder.Services.AddSingleton<IPdfReportService, PdfReportService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
