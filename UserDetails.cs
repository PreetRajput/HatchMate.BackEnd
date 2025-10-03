using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class UserDetails
{
    [BsonId]
    public string? id { get; set; }

    [BsonElement("username")]
    public string? username { get; set; }


    [BsonElement("petname")]
    public string? petName { get; set; }

    [BsonElement("petnum")]
    public int petNum { get; set; }


    [BsonElement("tasks")]
    public List<string>? task { get; set; }

}
