using MoviesApis.Models;

namespace MoviesApis.Services
{
    public interface IGenerasService
    {
        Task<IEnumerable<Genera>> GetAll();
        Task<Genera> GetById(byte id);

        Task<Genera> Add(Genera genera);

        Genera Update(Genera genera);

        Genera Delete(Genera genera);

        Task<bool> IsValidGenera(byte id);


    }
}
