using MongoDB.Bson.Serialization.Attributes;
using System;

namespace QLBaoHiemNhanTho.Models
{
    public class BoiThuong
    {
        [BsonElement("MaBoiThuong")]
        public string MaBoiThuong { get; set; }

        [BsonElement("NgayYeuCau")]
        public DateTime NgayYeuCau { get; set; }

        [BsonElement("Loai")]
        public string Loai { get; set; }

        [BsonElement("SoTienYeuCau")]
        public decimal SoTienYeuCau { get; set; }

        [BsonElement("TrangThai")]
        public string TrangThai { get; set; }

        [BsonElement("NgayGiaiQuyet")]
        public DateTime? NgayGiaiQuyet { get; set; }

        [BsonElement("SoTienChiTraThucTe")]
        public decimal? SoTienChiTraThucTe { get; set; }

        [BsonElement("GhiChu")]
        public string GhiChu { get; set; }
    }
}
