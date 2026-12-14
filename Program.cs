using buoi28_bt_signalr_nhanvien.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddSignalR();

// HttpClient có tên cho Hub gọi API nhân viên
builder.Services.AddHttpClient("api-nhanvien", client =>
{
    client.BaseAddress = new Uri("https://svcy.myclass.vn/api/");
    client.Timeout = TimeSpan.FromMinutes(1);
});

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapHub<NhanVienHub>("/nhanvien-hub");
app.MapFallbackToPage("/_Host");

app.Run();
