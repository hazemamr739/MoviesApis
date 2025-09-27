namespace MoviesApis.Models
{
    public class Movie
    {
        public int Id { get; set; }
        [MaxLength(250)]
        public string Title { get; set; }
       
        public int Year { get; set; }

        public double Rate { get; set; }
        public string StoreLine { get; set; }
        public byte[] Poster { get; set; }
        public byte GeneraId { get; set; }
        public Genera Genera { get; set; }
    }
}
