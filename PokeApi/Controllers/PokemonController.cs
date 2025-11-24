using System.Threading.Tasks;
using System.Web.Mvc;
using PokeApi.Services;

public class PokemonController : Controller
{
    private readonly PokeApiService _pokeService;

    public PokemonController()
    {
        _pokeService = new PokeApiService();
    }

    public ActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<ActionResult> Index(string nombre)
    {
        if (string.IsNullOrEmpty(nombre))
        {
            ViewBag.Error = "Ingrese un nombre";
            return View();
        }

        var pokemon = await _pokeService.GetPokemon(nombre);

        if (pokemon == null)
        {
            ViewBag.Error = "Pokémon no encontrado";
            return View();
        }

        return View(pokemon);
    }
}
