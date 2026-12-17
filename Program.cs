using HotelHub.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".HotelHub.Session";
    options.Cookie.SameSite = SameSiteMode.Lax;
});

builder.Services.AddSingleton<XmlCustomerService>();
builder.Services.AddSingleton<RoomXmlService>();
builder.Services.AddSingleton<LinqXmlBookingService>();
builder.Services.AddSingleton<HtmlExportService>();
builder.Services.AddSingleton<HotelRepository>();
builder.Services.AddSingleton<SyncService>();
builder.Services.AddSingleton<ReportService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
