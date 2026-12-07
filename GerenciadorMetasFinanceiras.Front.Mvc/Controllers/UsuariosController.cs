using GerenciadorMetasFinanceiras.Front.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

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

        [HttpGet]
        public IActionResult Criar()
        {
            return View(new UsuarioFormularioViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(UsuarioFormularioViewModel formulario)
        {
            HttpResponseMessage resposta = await api.PostAsJsonAsync("api/usuarios", formulario);

            if (!resposta.IsSuccessStatusCode)
            {
                    ViewData["Erro"] = await LerMensagemErro(resposta, "Não foi possível cadastrar o usuário.");
                   
                return View(formulario);
            }

            TempData["Sucesso"] = "Usuário cadastrado com sucesso.";

            return RedirectToAction(nameof(Index));
        }

        private static async Task<string> LerMensagemErro(HttpResponseMessage resposta, string mensagemPadrao)
        {
            try
            {
                using JsonDocument json = JsonDocument.Parse(await resposta.Content.ReadAsStringAsync());
                JsonElement raiz = json.RootElement;

                if (raiz.TryGetProperty("message", out JsonElement mensagem))
                {
                    return mensagem.GetString() ?? mensagemPadrao;
                }

                if (raiz.TryGetProperty("errors", out JsonElement erros))
                {
                    List<string> mensagens = new List<string>();

                    foreach (JsonProperty campo in erros.EnumerateObject())
                    {
                        foreach (JsonElement item in campo.Value.EnumerateArray())
                        {
                            mensagens.Add(item.GetString() ?? string.Empty);
                        }
                    }

                    return string.Join(" ", mensagens);
                }
            }
            catch (JsonException)
            {
            }

            return mensagemPadrao;
        }
    }
}