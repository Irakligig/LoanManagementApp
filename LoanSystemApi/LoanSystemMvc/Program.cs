using LoanSystemMvc.Services;

namespace LoanSystemMvc
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Add after builder.Services.AddControllers();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            // Add HttpClient with your API URL
            builder.Services.AddHttpClient<ILoanSystemApiClient, LoanSystemApiClient>((serviceProvider, client) =>
            {
                // Change port if your API runs on different port
                client.BaseAddress = new Uri("https://localhost:7125/");
                client.Timeout = TimeSpan.FromSeconds(30);
            });



            // Add session for TempData
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(20);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            

            
            if (app.Environment.IsDevelopment())
            {
                app.UseCors("AllowAll");
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();
            app.UseSession(); // Add this line

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Apply}/{action=Index}/{id?}");

            app.Run();
        }
    }
}