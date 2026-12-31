using PaStudy.Infrastructure.ConfigureDependencies;
using PaStudy.Infrastructure.ConfigureDependencies.BindConfigurations;
using PaStudy.Infrastructure.Extensions;
using PavStudy.API.ErrorHandling;
using PavStudy.API.Extensions;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAntiforgery();
builder.Services.AddProblemDetails();
builder.Services.AddResponseCompression(options => options.EnableForHttps = true);
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddDbDependencies(builder.Configuration).AddInfrastructureIdentity(builder.Configuration);
builder.Services.BindCloudinaryConfiguration(builder.Configuration);

builder.Services.AddDependencyInjection();
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("CorsPolicy", policy =>
    {
        policy.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:4200");
    });
});
var app = builder.Build();
app.UseResponseCompression();
app.UseSerilogRequestLogging();
app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("CorsPolicy");

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();
app.Map("/", () => Results.Redirect("/api"));
app.MapEndpoints();
app.ApplyDockerMigrations();
app.Run();
