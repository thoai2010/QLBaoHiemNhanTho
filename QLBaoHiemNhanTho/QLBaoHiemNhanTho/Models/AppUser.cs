using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace QLBaoHiemNhanTho.Models
{
    [BsonIgnoreExtraElements]
    public class AppUser
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public string Id { get; set; } 

        [BsonElement("UserName")]
        public string UserName { get; set; }

        [BsonElement("Email")]
        public string Email { get; set; }

        [BsonElement("Phone")]
        [BsonIgnoreIfNull]
        public string Phone { get; set; }

        // Lưu password đã hash
        [BsonElement("PasswordHash")]
        public string PasswordHash { get; set; }

        [BsonElement("FullName")]
        [BsonIgnoreIfNull]
        public string FullName { get; set; }

        [BsonElement("Role")]
        public string Role { get; set; } = "User";
    }
}
