namespace MoviesApis.Dtos
{
    public class MoviesDetailsDto
    {
        // For Get && Read
        public int Id { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public double Rate { get; set; }
        public string StoreLine { get; set; }
        public byte[] Poster { get; set; }
        public string GeneraName { get; set; }
        public byte GeneraId { get; set; }
    }
}
