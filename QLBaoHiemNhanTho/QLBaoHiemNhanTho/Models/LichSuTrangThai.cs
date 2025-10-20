using MongoDB.Bson.Serialization.Attributes;

namespace QLBaoHiemNhanTho.Models
{
    [BsonIgnoreExtraElements]
    public class LichSuTrangThai
    {
        [BsonElement("TrangThai")]
        public string TrangThai { get; set; }

        [BsonElement("Ngay")]
        public string Ngay { get; set; }
    }
}
