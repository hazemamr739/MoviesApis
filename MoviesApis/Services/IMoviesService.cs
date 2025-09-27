using MoviesApis.Models;

namespace MoviesApis.Services
{
    public interface IMoviesService
    {
        Task<IEnumerable<Movie>> GetAll(byte generaId = 0);
        Task<Movie> GetById(int id);
        // There's one here GetByGeneraId in the controller but not in the service interface

        Task<Movie> Add(Movie movie);
        Movie Update(Movie movie);
        Movie Delete(Movie movie);

    }
}
