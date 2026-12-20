using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AspCoreFirstApp.Models;

public class Review
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    // Id of the movie in the SQL Server catalogue.
    public int MovieId { get; set; }

    [Range(1, 5, ErrorMessage = "La note doit être comprise entre 1 et 5.")]
    public int Rating { get; set; } = 5;

    [StringLength(1000)]
    public string? Comment { get; set; }
    public List<string> Tags { get; set; } = new();

    // Optional fields: only stored when filled in (variable schema).
    [BsonIgnoreIfNull]
    public bool? Spoiler { get; set; }

    [BsonIgnoreIfNull]
    public string? Language { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Any other field found in a document ends up here.
    [BsonExtraElements]
    public BsonDocument? Extra { get; set; }
}
