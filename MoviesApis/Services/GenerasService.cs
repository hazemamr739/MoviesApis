using MoviesApis.Models;

namespace MoviesApis.Services
{

    public class GenerasService : IGenerasService
    {
        #region private Fields , ctor
        private readonly ApplicationDbContext _context;
        public GenerasService(ApplicationDbContext context)
        {
            _context = context;
        }
        #endregion

        #region Get Endpoints
        public async Task<IEnumerable<Genera>> GetAll()
        {
            var generas = await _context.Generas.OrderBy(e => e.Name).ToListAsync();
            return generas;
        }

        public async Task<Genera> GetById(byte id)
        {

            var genera = await _context.Generas.SingleOrDefaultAsync(e => e.Id == id);


            return genera;
        }
        #endregion

        #region Post Endpoints
        public async Task<Genera> Add(Genera genera)
        {
            await _context.AddAsync(genera);
            _context.SaveChanges();
            return genera;

        }
        #endregion

        #region Delete Endpoints
        public Genera Delete(Genera genera)
        {
            _context.Remove(genera);
            _context.SaveChanges();
            return genera;
        }
        #endregion

        #region Put Endpoints
        public Genera Update(Genera genera)
        {
            _context.Update(genera);
            _context.SaveChanges();
            return genera;

        }

        public  Task<bool> IsValidGenera(byte id)
        {
            return _context.Generas.AnyAsync(e => e.Id == id);

           
        }
        #endregion
    }
}
