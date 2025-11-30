using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using perfil.front;
using perfil.front.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configuración del HttpClient: APUNTA AL BACK-END PUBLICADO (Somee)
// Se cambia localhost por tu dominio real en Somee.
builder.Services.AddScoped(sp => new HttpClient
{
    // IMPORTANTE: Según la imagen, tu backend está en HTTP.
    // Si tu frontend carga con HTTPS, es posible que el navegador bloquee esta petición
    // por "Contenido Mixto" (Mixed Content). Si eso pasa, intenta usar http:// en el navegador para ver tu web.
    BaseAddress = new Uri("http://josuesena.somee.com/")
});

builder.Services.AddScoped<PerfilService>();

await builder.Build().RunAsync();