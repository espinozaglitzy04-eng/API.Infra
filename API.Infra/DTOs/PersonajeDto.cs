namespace API.Infra.DTOs
{
    public class PersonajeDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Status { get; set; }
        public string? Species { get; set; }
        public string? Image { get; set; }
    }

    public class RickAndMortyResponse
    {
        public List<PersonajeDto> Results { get; set; }
    }
}
