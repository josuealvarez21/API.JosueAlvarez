using Microsoft.EntityFrameworkCore;
using perfil.back.Data;
using Microsoft.Extensions.FileProviders;
using Microsoft.AspNetCore.Hosting;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

// ** SOLUCIÓN FINAL PARA EL ERROR 400 (Límite Máximo: ~2 GB) **
long maxRequestSize = 2147483647;

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestBodySize = maxRequestSize;
});
// ******************************************************************************

// Configuración de DbContext con SQL Server
// NOTA IMPORTANTE: Asegúrate de que tu appsettings.json tenga la cadena de conexión de producción (la de Somee), no la local.
builder.Services.AddDbContext<PerfilDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuración de CORS: ACTUALIZADO SEGÚN IMAGEN DE SMARTERASP
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorClientPolicy",
        policy =>
        {
            // Aquí agregamos la URL de tu Frontend (SmarterASP)
            // Se agregan tanto http como https por seguridad
            policy.WithOrigins(
                    "http://josuedalvarez-001-site1.anytempurl.com",
                    "https://josuedalvarez-001-site1.anytempurl.com"
                   )
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddSingleton<IWebHostEnvironment>(builder.Environment);

var app = builder.Build();

// IMPORTANTE: En producción (Somee), Environment no suele ser "Development".
// Si quieres ver Swagger en Somee, saca estas líneas del 'if' o cambia la configuración en el servidor.
// Para propósitos de depuración, a veces es útil dejarlo activo temporalmente:
// if (app.Environment.IsDevelopment())
// {
app.UseSwagger();
app.UseSwaggerUI();
// }

app.UseHttpsRedirection();

// Habilitar CORS
app.UseCors("BlazorClientPolicy");

// --- CONFIGURACIÓN DE ARCHIVOS ESTÁTICOS (IMÁGENES) ---
var imageUploadPath = Path.Combine(Directory.GetCurrentDirectory(), "Images");
if (!Directory.Exists(imageUploadPath))
{
    Directory.CreateDirectory(imageUploadPath);
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(imageUploadPath),
    RequestPath = "/Images"
});
// -----------------------------------------------------

app.UseAuthorization();
app.MapControllers();
app.Run();