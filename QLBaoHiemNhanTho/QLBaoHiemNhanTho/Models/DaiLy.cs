using MongoDB.Bson.Serialization.Attributes;

namespace QLBaoHiemNhanTho.Models
{
    [BsonIgnoreExtraElements]
    public class DaiLy
    {
        [BsonElement("MaDaiLy")]
        public string MaDaiLy { get; set; }

        [BsonElement("HoTen")]
        public string HoTen { get; set; }

        [BsonElement("SoDienThoai")]
        public string SoDienThoai { get; set; }

        [BsonElement("Email")]
        public string Email { get; set; }

        [BsonElement("ChiNhanh")]
        public string ChiNhanh { get; set; }

        [BsonElement("NgayTuyenDung")]
        public string NgayTuyenDung { get; set; }

        [BsonElement("TrangThaiLamViec")]
        public string TrangThaiLamViec { get; set; }

        [BsonElement("MaQuanLy")]
        public string MaQuanLy { get; set; }
    }
}
