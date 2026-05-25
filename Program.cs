using Microsoft.EntityFrameworkCore;
using SchoolManager.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// ربط نص الاتصال بقاعدة البيانات
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();
// ---- بداية الكود الجديد لإنعاش وتحديث الأسماء ----
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<SchoolManager.Data.ApplicationDbContext>();

        // حذف قاعدة البيانات القديمة تماماً لكي تنزل الأسماء الجديدة
        context.Database.EnsureDeleted();

        // إعادة بناء قاعدة البيانات فوراً
        context.Database.EnsureCreated();

        // تشغيل تغذية البيانات بالأسماء الجديدة اللي عدلتيها
        SchoolManager.Data.SeedData.Initialize(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "حدث خطأ أثناء التحديث.");
    }
}
// ---- نهاية الكود الجديد ----
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// هذا السطر يخبر السيرفر بأن يفتح صفحة الطلاب فوراً عند التشغيل
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Students}/{action=Index}/{id?}");

app.Run();