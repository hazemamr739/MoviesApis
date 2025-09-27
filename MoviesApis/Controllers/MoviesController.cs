using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MoviesApis.Dtos;
using MoviesApis.Models;
using MoviesApis.Services;



namespace MoviesApis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        #region private Fields
        private readonly IMoviesService _moviesService;
        private readonly IGenerasService _generasService;
        private readonly IMapper _mapper;

        private readonly List<string> _allowedExtensions = new List<string> { ".jpg", ".png" };
        private const long _maxAllowedPosterSize = 10485760;
        #endregion

        #region ctor
        public MoviesController(IGenerasService generasService, IMoviesService moviesService, IMapper mapper)
        {
            _generasService = generasService;
            _moviesService = moviesService;
            _mapper = mapper;
        }
        #endregion

        #region Get Endpoints
        [HttpGet]

        public async Task<IActionResult> GetAsync()
        {
            var movies = await _moviesService.GetAll();
            var data = _mapper.Map<IEnumerable<MoviesDetailsDto>>(movies);
            return Ok(data);
        }

        [HttpGet("id")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var movie = await _moviesService.GetById(id);

            if (movie == null)
            {
                return NotFound();
            }
            var dto =_mapper.Map<MoviesDetailsDto>(movie);

            return Ok(dto);
        }

        [HttpGet("GetByGeneraId")]
        public async Task<IActionResult> GetByGeneraIdAsync(byte generaId)
        {
            var movies = await _moviesService.GetAll(generaId);

            var data = _mapper.Map<IEnumerable<MoviesDetailsDto>>(movies);
            return Ok(data);
        }
        #endregion

        #region Post Endpoints
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromForm] MovieDto dto)
        {
            if (dto.Poster == null)
            {
                return BadRequest("Poster is required!");
            }
            if (!_allowedExtensions.Contains(Path.GetExtension(dto.Poster.FileName).ToLower()))
                return BadRequest("Only .png and .jpg images are allowed!");
            if (dto.Poster.Length > _maxAllowedPosterSize)
            {
                return BadRequest("Max allowed size for poster is 10MB!");
            }
            var isValidGenera = await _generasService.IsValidGenera(dto.GeneraId);
            if (!isValidGenera)
            {
                return BadRequest("Invalid genera id");
            }
            using var dataStream = new MemoryStream();
            await dto.Poster.CopyToAsync(dataStream);
            Movie movie =_mapper.Map<Movie>(dto);
            movie.Poster = dataStream.ToArray();

            await _moviesService.Add(movie);
            return Ok(movie);
        }
        #endregion

        #region Delete Endpoints

        [HttpDelete("id")]
        public async Task<IActionResult> DeleteAsync(int id)
        {

            var movie = await _moviesService.GetById(id);
            if (movie == null)
            {
                return NotFound($"No movie was found with the id {id}");
            }
            _moviesService.Delete(movie);

            return Ok(movie);
        }
        #endregion

        #region Put Endpoints
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromForm] MovieDto dto)
        {
            var movie = await _moviesService.GetById(id);


            if (movie == null)
            {
                return NotFound($"No movie was found with the id {id}");
            }
            var isValidGenera = await _generasService.IsValidGenera(dto.GeneraId);
            if (!isValidGenera)
            {
                return BadRequest("Invalid genera id");
            }
            if (dto.Poster != null)
            {
                if (!_allowedExtensions.Contains(Path.GetExtension(dto.Poster.FileName).ToLower()))
                    return BadRequest("Only .png and .jpg images are allowed!");

                if (dto.Poster.Length > _maxAllowedPosterSize)
                    return BadRequest("Max allowed size for poster is 1MB!");

                using var dataStream = new MemoryStream();

                await dto.Poster.CopyToAsync(dataStream);

                movie.Poster = dataStream.ToArray();
            }


            movie.Title = dto.Title;
            movie.Year = dto.Year;
            movie.Rate = dto.Rate;
            movie.StoreLine = dto.StoreLine;
            movie.GeneraId = dto.GeneraId;

            _moviesService.Update(movie);
            return Ok(movie);
        }

        #endregion
    }
}
