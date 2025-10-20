using MongoDB.Bson.Serialization.Attributes;

namespace QLBaoHiemNhanTho.Models
{
    [BsonIgnoreExtraElements]
    public class ThanhToan
    {
        [BsonElement("MaThanhToan")]
        public string MaThanhToan { get; set; }

        [BsonElement("NgayThanhToan")]
        public string NgayThanhToan { get; set; }

        [BsonElement("SoTien")]
        public double SoTien { get; set; }

        [BsonElement("PhuongThuc")]
        [BsonIgnoreIfNull]
        public string PhuongThuc { get; set; }

        [BsonElement("PhuongThucThanhToan")]
        [BsonIgnoreIfNull]
        public string PhuongThucThanhToan { get; set; }

        [BsonElement("TrangThai")]
        [BsonIgnoreIfNull]
        public string TrangThai { get; set; }

        [BsonElement("TrangThaiThanhToan")]
        [BsonIgnoreIfNull]
        public string TrangThaiThanhToan { get; set; }

        [BsonElement("KyThanhToan")]
        public string KyThanhToan { get; set; }

        [BsonElement("SoBienLai")]
        public string SoBienLai { get; set; }
    }
}
