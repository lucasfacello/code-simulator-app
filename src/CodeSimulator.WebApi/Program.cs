using CodeSimulator.WebApi;

var builder = WebApplication.CreateBuilder(args);

// Configuration & CORS
builder.Services.ConfigureCors(builder.Configuration);

// Service registrations
builder.Services.AddApplicationServices();
builder.Services.AddPersistenceServices(builder.Configuration);
builder.Services.AddPluginServices();
builder.Services.AddWebApiServices();

var app = builder.Build();

app.UseCors("AllowFrontendApp");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
