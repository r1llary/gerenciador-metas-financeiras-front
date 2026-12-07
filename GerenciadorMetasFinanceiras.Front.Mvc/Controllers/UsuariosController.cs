using System.Text.Json;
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

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            RespostaApi<List<UsuarioViewModel>>? resposta = await api.GetFromJsonAsync<RespostaApi<List<UsuarioViewModel>>>("api/usuarios");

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

        [HttpGet]
        public async Task<IActionResult> Editar(long id)
        {
            HttpResponseMessage resposta = await api.GetAsync($"api/usuarios/{id}");

            if (!resposta.IsSuccessStatusCode)
            {
                TempData["Erro"] = await LerMensagemErro(resposta, "Usuário não encontrado.");
                return RedirectToAction(nameof(Index));
            }

            RespostaApi<UsuarioViewModel>? conteudo = await resposta.Content.ReadFromJsonAsync<RespostaApi<UsuarioViewModel>>();

            UsuarioFormularioViewModel formulario = new UsuarioFormularioViewModel
            {
                Nome = conteudo!.Dados!.Nome,
                Email = conteudo.Dados.Email
            };

            ViewData["Id"] = id;

            return View(formulario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(long id, UsuarioFormularioViewModel formulario)
        {
            HttpResponseMessage resposta = await api.PutAsJsonAsync($"api/usuarios/{id}", formulario);

            if (!resposta.IsSuccessStatusCode)
            {
                ViewData["Erro"] = await LerMensagemErro(resposta, "Não foi possível atualizar o usuário.");
                ViewData["Id"] = id;
                return View(formulario);
            }

            TempData["Sucesso"] = "Usuário atualizado com sucesso.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(long id)
        {
            HttpResponseMessage resposta = await api.DeleteAsync($"api/usuarios/{id}");

            if (!resposta.IsSuccessStatusCode)
            {
                TempData["Erro"] = await LerMensagemErro(resposta, "Não foi possível excluir o usuário.");
            }
            else
            {
                TempData["Sucesso"] = "Usuário excluído com sucesso.";
            }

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