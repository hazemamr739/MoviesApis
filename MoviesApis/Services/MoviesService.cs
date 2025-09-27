using MoviesApis.Dtos;
using MoviesApis.Models;

namespace MoviesApis.Services
{
    public class MoviesService : IMoviesService
    {
        #region ctor , private fields
        private readonly ApplicationDbContext _context;
        public MoviesService(ApplicationDbContext context)
        {
            _context = context;
        }
        #endregion



        public async Task<IEnumerable<Movie>> GetAll(byte generaId = 0)
        {
            var movies = await _context.Movies
                .Include(e => e.Genera)
                .Where(e=> e.GeneraId == generaId || generaId == 0)
                .OrderByDescending(e => e.Rate)
                .ToListAsync();
            return movies;
        }

        public async Task<Movie> GetById(int id)
        {
            var movie = await _context.Movies
               .Include(e => e.Genera)
               .SingleOrDefaultAsync(e => e.Id == id);

            return movie;
        }

        public async Task<Movie> Add(Movie movie)
        {
            await _context.Movies.AddAsync(movie);
            await _context.SaveChangesAsync();
            return movie;
        }
        public Movie Update(Movie movie)
        {
            _context.Movies.Update(movie);
            _context.SaveChanges();
            return movie;
        }

        public Movie Delete(Movie movie)
        {
            _context.Movies.Remove(movie);
            _context.SaveChanges();
            return movie;
        }
    }
}
