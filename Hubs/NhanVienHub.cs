using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using buoi28_bt_signalr_nhanvien.Models.DTO;
using Microsoft.AspNetCore.SignalR;

namespace buoi28_bt_signalr_nhanvien.Hubs
{
    public class NhanVienHub : Hub
    {
        public const string ClientName = "api-nhanvien";
        private const string Api = "QuanLyNhanVienApi/";
        private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

        private readonly IHttpClientFactory _httpClientFactory;

        public NhanVienHub(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private HttpClient CreateClient() => _httpClientFactory.CreateClient(ClientName);

        private static bool HopLe(NhanVienWSDTO nv)
        {
            return nv != null && Validator.TryValidateObject(nv, new ValidationContext(nv), new List<ValidationResult>(), true);
        }

        // GET danh sách -> broadcast ReceiveAllNhanVien
        public async Task GetAllNhanVien()
        {
            var http = CreateClient();
            var res = await http.GetAsync(Api + "LayDanhSachNhanVien");
            if (res.StatusCode == HttpStatusCode.OK)
            {
                var ds = await res.Content.ReadFromJsonAsync<NhanVienWSDTO[]>(JsonOpts) ?? Array.Empty<NhanVienWSDTO>();
                await Clients.All.SendAsync("ReceiveAllNhanVien", ds);
            }
        }

        // GET 1 nhân viên: 200 -> ReceiveNhanVien, 404 -> NhanVienNotFound
        public async Task GetNhanVienById(int ma)
        {
            var http = CreateClient();
            var res = await http.GetAsync($"{Api}LayThongTinNhanVien?maNhanVien={ma}");
            if (res.StatusCode == HttpStatusCode.OK)
            {
                var nv = await res.Content.ReadFromJsonAsync<NhanVienWSDTO>(JsonOpts);
                if (nv != null)
                {
                    await Clients.All.SendAsync("ReceiveNhanVien", nv);
                    return;
                }
            }
            await Clients.All.SendAsync("NhanVienNotFound", ma);
        }

        // POST thêm -> GetAllNhanVien. Trả true nếu thêm thành công (giá trị trả về chỉ gửi cho người gọi)
        public async Task<bool> InsertNhanVien(NhanVienWSDTO nv)
        {
            if (!HopLe(nv)) return false;

            var http = CreateClient();

            // Kiểm tra trùng mã: LayThongTinNhanVien trả 200 nghĩa là mã đã tồn tại
            var check = await http.GetAsync($"{Api}LayThongTinNhanVien?maNhanVien={nv.MaNhanVien}");
            if (check.StatusCode == HttpStatusCode.OK) return false;

            var res = await http.PostAsJsonAsync(Api + "ThemNhanVien", nv, JsonOpts);
            if (res.StatusCode != HttpStatusCode.OK) return false;

            await GetAllNhanVien();
            return true;
        }

        // PUT cập nhật (204) -> GetNhanVienById + GetAllNhanVien
        public async Task<bool> UpdateNhanVien(NhanVienWSDTO nv)
        {
            if (!HopLe(nv)) return false;

            var http = CreateClient();
            var res = await http.PutAsJsonAsync($"{Api}CapNhatThongTinNhanVien?maNhanVien={nv.MaNhanVien}", nv, JsonOpts);
            if (res.StatusCode != HttpStatusCode.NoContent && !res.IsSuccessStatusCode) return false;

            await GetNhanVienById(nv.MaNhanVien);
            await GetAllNhanVien();
            return true;
        }

        // DELETE (BẪY: tham số tên là maSinhVien) -> GetAllNhanVien
        public async Task DeleteNhanVien(int ma)
        {
            var http = CreateClient();
            var res = await http.DeleteAsync($"{Api}XoaNhanVien?maSinhVien={ma}");
            if (res.IsSuccessStatusCode)
            {
                await GetAllNhanVien();
            }
        }

        // Phát bản nháp đang gõ cho mọi client kèm connectionId người gửi
        public async Task EditingNhanVien(NhanVienWSDTO nv)
        {
            await Clients.All.SendAsync("ReceiveEditingNhanVien", Context.ConnectionId, nv);
        }
    }
}
