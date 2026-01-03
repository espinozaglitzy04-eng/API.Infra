using API.Infra.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Infra.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PersonajesController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public PersonajesController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // GET: api/Personajes (Traer todos)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _httpClient.GetAsync("https://rickandmortyapi.com/api/character");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<RickAndMortyResponse>();
                return Ok(data.Results);
            }
            return BadRequest("No se pudo obtener la lista.");
        }

        // GET: api/Personajes/5 (Traer uno solo por ID)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _httpClient.GetAsync($"https://rickandmortyapi.com/api/character/{id}");
            if (response.IsSuccessStatusCode)
            {
                var personaje = await response.Content.ReadFromJsonAsync<PersonajeDto>();
                return Ok(personaje);
            }
            return NotFound($"No se encontró el personaje con ID {id}");
        }
    }
}
