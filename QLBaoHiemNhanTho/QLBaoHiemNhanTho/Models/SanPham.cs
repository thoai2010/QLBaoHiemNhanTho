using MongoDB.Bson.Serialization.Attributes;

namespace QLBaoHiemNhanTho.Models
{
    [BsonIgnoreExtraElements]
    public class SanPham
    {
        [BsonElement("MaSanPham")]
        public string MaSanPham { get; set; }

        [BsonElement("TenSanPham")]
        [BsonIgnoreIfNull]
        public string TenSanPham { get; set; }

        [BsonElement("MoTa")]
        [BsonIgnoreIfNull]
        public string MoTa { get; set; }

        [BsonElement("SoTienBaoHiem")]
        [BsonIgnoreIfNull]
        public double? SoTienBaoHiem { get; set; }

        [BsonElement("TyLePhi")]
        [BsonIgnoreIfNull]
        public double? TyLePhi { get; set; }

        [BsonElement("ThoiHan")]
        [BsonIgnoreIfNull]
        public string ThoiHan { get; set; }

        [BsonElement("LoaiSanPham")]
        [BsonIgnoreIfNull]
        public string LoaiSanPham { get; set; }

        [BsonElement("DieuKhoan")]
        [BsonIgnoreIfNull]
        public string DieuKhoan { get; set; }
    }
}
