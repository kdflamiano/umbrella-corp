using UmbrellaCorp.Plugins.DataStore.Repositories;
using UmbrellaCorp.UseCases.CustomerUseCases;
using UmbrellaCorp.UseCases.PluginsDataStoreInterfaces;
using UmbrellaCorp.UseCases.UseCaseInterfaces;
using UmbrellaCorp.WebApp.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

builder.Services.AddSingleton(serviceProvider =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("DefaultConnection") ??
                                        throw new ApplicationException("The connection string is null");

    return new SqlConnectionRepository(connectionString);
});

builder.Services.AddSingleton<WeatherForecastService>();

builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

builder.Services.AddTransient<IGetCustomerUseCase, GetCustomerUseCase>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
