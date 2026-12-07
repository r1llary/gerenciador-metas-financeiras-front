using GerenciadorMetasFinanceiras.Front.Mvc.Models;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorMetasFinanceiras.Front.Mvc.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly HttpClient api;

        public UsuariosController(IHttpClientFactory fabricaHttp)
        {
            api = fabricaHttp.CreateClient("Api");
        }

        public async Task<IActionResult> Index()
        {
            RespostaApi<List<UsuarioViewModel>>? resposta =
                await api.GetFromJsonAsync<RespostaApi<List<UsuarioViewModel>>>("api/usuarios");

            return View(resposta?.Dados ?? new List<UsuarioViewModel>());
        }
    }
}