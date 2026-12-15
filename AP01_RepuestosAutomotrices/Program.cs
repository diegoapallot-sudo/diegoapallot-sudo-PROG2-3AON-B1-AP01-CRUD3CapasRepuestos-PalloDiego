
using AP01_RepuestosAutomotrices.Datos;
using AP01_RepuestosAutomotrices.Negocio;

var builder = WebApplication.CreateBuilder(args);

// Servicios MVC
builder.Services.AddControllersWithViews();

// Registrar repositorios (Capa Datos)
builder.Services.AddScoped<CategoriaRepositorio>();
builder.Services.AddScoped<RepuestoRepositorio>();

// Registrar servicios (Capa Negocio)
builder.Services.AddScoped<CategoriaServicio>();
builder.Services.AddScoped<RepuestoServicio>();

// Configuración de seguridad
builder.Services.AddAntiforgery();
builder.Services.AddResponseCaching();
builder.Services.AddResponseCompression();

// Configurar límite de tamaño de solicitud
builder.Services.Configure<IISServerOptions>(options =>
{
    options.MaxRequestBodySize = 104857600; // 100 MB
});

var app = builder.Build();

// Configuración del entorno
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Middleware de seguridad
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
    context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");
    context.Response.Headers.Add("Permissions-Policy", "geolocation=(), microphone=(), camera=()");
    await next();
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseResponseCaching();
app.UseResponseCompression();

app.UseRouting();

app.UseAuthorization();

// Ruta inicial del sistema
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Repuesto}/{action=Index}/{id?}");

app.Run();
