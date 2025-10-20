using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace QLBaoHiemNhanTho.Models
{
    [BsonIgnoreExtraElements] 
    public class Customer
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public string _id { get; set; }

        [BsonElement("MaKhachHang")]
        public string MaKhachHang { get; set; }

        [BsonElement("HoTen")]
        public string HoTen { get; set; }

        [BsonElement("NgaySinh")]
        public string NgaySinh { get; set; }

        [BsonElement("GioiTinh")]
        public string GioiTinh { get; set; }

        [BsonElement("CMND_CCCD")]
        public string CMND_CCCD { get; set; }

        [BsonElement("SoDienThoai")]
        public string SoDienThoai { get; set; }

        [BsonElement("Email")]
        public string Email { get; set; }

        [BsonElement("DiaChi")]
        public string DiaChi { get; set; }

        [BsonElement("NgheNghiep")]
        public string NgheNghiep { get; set; }

        [BsonElement("TinhTrangHonNhan")]
        public string TinhTrangHonNhan { get; set; }

        [BsonElement("NgayThamGia")]
        public string NgayThamGia { get; set; }

        [BsonElement("TrangThai")]
        public string TrangThai { get; set; }

        [BsonElement("HopDongs")]
        public List<HopDong> HopDongs { get; set; }
    }
}
