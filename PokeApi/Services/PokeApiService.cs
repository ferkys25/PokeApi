using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using PokeApi.Models;

namespace PokeApi.Services
{
    public class PokeApiService
    {
        private readonly HttpClient _httpClient;

        public PokeApiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<Pokemon> GetPokemon(string name)
        {
            string url = $"https://pokeapi.co/api/v2/pokemon/{name.ToLower()}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return null;

            string json = await response.Content.ReadAsStringAsync();
            var data = JObject.Parse(json);

            return new Pokemon
            {
                Id = (int)data["id"],
                Name = (string)data["name"],
                Height = (int)data["height"],
                Weight = (int)data["weight"]
            };
        }
    }
}