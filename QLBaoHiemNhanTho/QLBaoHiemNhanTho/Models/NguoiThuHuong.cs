using MongoDB.Bson.Serialization.Attributes;

namespace QLBaoHiemNhanTho.Models
{
    [BsonIgnoreExtraElements]
    public class NguoiThuHuong
    {
        [BsonElement("MaThuHuong")]
        public string MaThuHuong { get; set; }

        [BsonElement("HoTen")]
        public string HoTen { get; set; }

        [BsonElement("QuanHe")]
        public string QuanHe { get; set; }

        [BsonElement("NgaySinh")]
        public string NgaySinh { get; set; }

        [BsonElement("SoDienThoai")]
        [BsonIgnoreIfNull]
        public string SoDienThoai { get; set; }

        [BsonElement("CMND_CCCD")]
        [BsonIgnoreIfNull]
        public string CMND_CCCD { get; set; }

        [BsonElement("TyLeHuong")]
        public double TyLeHuong { get; set; }
    }
}
