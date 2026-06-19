
WebApplicationBuilder RK = WebApplication.CreateBuilder(args);

RK.Services.AddControllersWithViews();
WebApplication Mainmiddlewares = RK.Build();

Mainmiddlewares.UseRouting();

Mainmiddlewares.MapControllerRoute(
    name: "default",
    pattern: "{controller=Project}/{action=Name}/{id?}");

Mainmiddlewares.Run();
