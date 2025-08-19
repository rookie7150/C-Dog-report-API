namespace FindDogApi.Models
{
    public class DogUpdateDto
    {
        public required string Name { get; set; }
        public required string Breed { get; set; }
        public required string Feature { get; set; }
        public required string Location { get; set; }
        public required DateTime Time { get; set; }
        public required string PhotoUrl { get; set; }
        public required string Note { get; set; }
    }
}