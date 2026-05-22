using Microsoft.EntityFrameworkCore;
using PJATK_APBD_EFCORECODEFIRST.Context;
using PJATK_APBD_EFCORECODEFIRST.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IPCService, PCService>();

builder.Services.AddControllers();

var app = builder.Build();

app.UseAuthorization();
app.MapControllers();

app.Run();