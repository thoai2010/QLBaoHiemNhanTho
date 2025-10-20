using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace QLBaoHiemNhanTho.Models
{
    [BsonIgnoreExtraElements]
    public class HopDong
    {
        [BsonElement("MaHopDong")]
        public string MaHopDong { get; set; }

        [BsonElement("SanPham")]
        public SanPham SanPham { get; set; }

        [BsonElement("DaiLy")]
        public DaiLy DaiLy { get; set; }

        [BsonElement("NgayBatDau")]
        public string NgayBatDau { get; set; }

        [BsonElement("NgayKetThuc")]
        public string NgayKetThuc { get; set; }

        [BsonElement("TrangThai")]
        [BsonIgnoreIfNull]
        public string TrangThai { get; set; }

        [BsonElement("TrangThaiHopDong")]
        [BsonIgnoreIfNull]
        public string TrangThaiHopDong { get; set; }

        [BsonElement("KyHanDongPhi")]
        public string KyHanDongPhi { get; set; }

        [BsonElement("SoTienDongPhi")]
        public double SoTienDongPhi { get; set; }

        [BsonElement("PhuongThucDongPhi")]
        [BsonIgnoreIfNull]
        public string PhuongThucDongPhi { get; set; }

        [BsonElement("PhuongThucThanhToan")]
        [BsonIgnoreIfNull]
        public string PhuongThucThanhToan { get; set; }

        [BsonElement("GhiChu")]
        public string GhiChu { get; set; }

        [BsonElement("NguoiThuHuong")]
        public List<NguoiThuHuong> NguoiThuHuong { get; set; }

        [BsonElement("ThanhToans")]
        public List<ThanhToan> ThanhToans { get; set; }

        [BsonElement("BoiThuongs")]
        public List<BoiThuong> BoiThuongs { get; set; }

        [BsonElement("LichSuTrangThai")]
        [BsonIgnoreIfNull]
        public List<LichSuTrangThai> LichSuTrangThai { get; set; }
    }
}
