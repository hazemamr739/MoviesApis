using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MoviesApis.Dtos;
using MoviesApis.Models;
using MoviesApis.Services;
using System.Reflection.Metadata.Ecma335;


namespace MoviesApis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenerasController : ControllerBase
    {
        private readonly IGenerasService _generasService;
        private readonly IMapper _mapper;       
        #region ctor
        public GenerasController(IGenerasService generasService, IMapper mapper)
        {

            _generasService = generasService;
            _mapper = mapper;
        }
        #endregion

        #region Get Endpoints
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var generas = await _generasService.GetAll();
            return Ok(generas);
        }

        #endregion

        #region Post, Put, Delete Endpoints

        [HttpPost]
        public async Task<IActionResult> CreateAsync(GeneraDto dto)
        {
            Genera genera = new()
            {
                Name = dto.Name
            };
            await _generasService.Add(genera);


            return Ok(genera);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSync(byte id, [FromBody] GeneraDto dto)
        {
            var genera = await _generasService.GetById(id);
            if (genera == null)
            {
                return NotFound($"No genera was found with id : {id}");

            }
            genera.Name = dto.Name;

            _generasService.Update(genera);
            return Ok(genera);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(byte id)
        {
            var genera = await _generasService.GetById(id);
            if (genera == null)
            {
                return NotFound($"No genera was found with id : {id}");

            }
            _generasService.Delete(genera);

            return Ok(genera);

        }
        #endregion
    }

}
