namespace gymApi.Models.DTOs
{
    public class UpdateLessonDto
    {

        public string Name { get; set; }
        public string Trainer { get; set; }
        public int DurationMinutes { get; set; }
        public int Level { get; set; }

    }
}
