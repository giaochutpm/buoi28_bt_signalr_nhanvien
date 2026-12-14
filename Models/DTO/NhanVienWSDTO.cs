using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.Json.Serialization;

namespace buoi28_bt_signalr_nhanvien.Models.DTO
{
    public class NhanVienWSDTO
    {
        // Bảng hệ số chức vụ: chọn chức vụ -> tự điền heSoChucVu
        public static readonly Dictionary<string, double> BangHeSoChucVu = new()
        {
            ["Sếp"] = 3,
            ["Trưởng phòng"] = 2,
            ["Nhân viên"] = 1
        };

        private static readonly CultureInfo ViVN = new("vi-VN");

        [JsonPropertyName("maNhanVien")]
        [Range(1, int.MaxValue, ErrorMessage = "Mã nhân viên phải là số nguyên lớn hơn 0")]
        public int MaNhanVien { get; set; }

        [JsonPropertyName("tenNhanVien")]
        [Required(ErrorMessage = "Tên nhân viên không được để trống")]
        [RegularExpression(@"^[\p{L}\s]+$", ErrorMessage = "Tên nhân viên chỉ được chứa chữ cái và khoảng trắng")]
        public string TenNhanVien { get; set; } = string.Empty;

        [JsonPropertyName("chucVu")]
        [Required(ErrorMessage = "Vui lòng chọn chức vụ")]
        public string ChucVu { get; set; } = "Nhân viên";

        [JsonPropertyName("heSoChucVu")]
        public double HeSoChucVu { get; set; } = 1;

        [JsonPropertyName("luongCoBan")]
        [Range(1_000_000, 20_000_000, ErrorMessage = "Lương cơ bản phải từ 1.000.000 đến 20.000.000")]
        public double LuongCoBan { get; set; } = 1_000_000;

        [JsonPropertyName("soGioLamTrongThang")]
        [Range(80, 200, ErrorMessage = "Số giờ làm trong tháng phải từ 80 đến 200")]
        public double SoGioLamTrongThang { get; set; } = 80;

        // ---- Thuộc tính tính toán (không serialize) ----
        [JsonIgnore]
        public double TongLuong => LuongCoBan * HeSoChucVu;

        [JsonIgnore]
        public string TongLuongHienThi => TongLuong.ToString("N0", ViVN) + " đ";

        [JsonIgnore]
        public string XepLoai => SoGioLamTrongThang >= 120 ? "Xuất sắc"
                               : SoGioLamTrongThang >= 100 ? "Giỏi"
                               : SoGioLamTrongThang >= 80 ? "Khá"
                               : "Trung bình";

        public NhanVienWSDTO Clone() => (NhanVienWSDTO)MemberwiseClone();

        public void CopyFrom(NhanVienWSDTO src)
        {
            MaNhanVien = src.MaNhanVien;
            TenNhanVien = src.TenNhanVien;
            ChucVu = src.ChucVu;
            HeSoChucVu = src.HeSoChucVu;
            LuongCoBan = src.LuongCoBan;
            SoGioLamTrongThang = src.SoGioLamTrongThang;
        }
    }
}
