var builder = WebApplication.CreateBuilder(args);

// Daftarkan controller dan Swagger

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// Aktifkan Swagger hanya saat development
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI();
    app.UseSwagger();
}

app.UseAuthorization();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();

