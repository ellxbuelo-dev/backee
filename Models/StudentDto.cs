using System.Text.Json.Serialization;

namespace Hello_world_1245.Models
{
    public class StudentDto
    {
        [JsonPropertyName("Id")]
        public Guid Id { get; set; }
        [JsonPropertyName("Name")]
        public string Name { get; set; }
        [JsonPropertyName("Surname")]
        public string Surname { get; set; }
        public StudentDto() { }
    }
}