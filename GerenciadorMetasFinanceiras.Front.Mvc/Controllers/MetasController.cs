using System.Text.Json;
using GerenciadorMetasFinanceiras.Front.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GerenciadorMetasFinanceiras.Front.Mvc.Controllers
{
    public class MetasController : Controller
    {
        private readonly HttpClient api;

        public MetasController(IHttpClientFactory fabricaHttp)
        {
            api = fabricaHttp.CreateClient("Api");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            RespostaApi<List<MetaViewModel>>? resposta = await api.GetFromJsonAsync<RespostaApi<List<MetaViewModel>>>("api/metas");

            return View(resposta?.Dados ?? new List<MetaViewModel>());
        }

        [HttpGet]
        public async Task<IActionResult> Criar()
        {
            await CarregarUsuarios();

            return View(new MetaFormularioViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(MetaFormularioViewModel formulario)
        {
            HttpResponseMessage resposta = await api.PostAsJsonAsync("api/metas", formulario);

            if (!resposta.IsSuccessStatusCode)
            {
                ViewData["Erro"] = await LerMensagemErro(resposta, "Não foi possível cadastrar a meta.");
                await CarregarUsuarios();
                return View(formulario);
            }

            TempData["Sucesso"] = "Meta cadastrada com sucesso.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(long id)
        {
            MetaViewModel? meta = await BuscarMeta(id);

            if (meta == null)
            {
                return RedirectToAction(nameof(Index));
            }

            MetaFormularioViewModel formulario = new MetaFormularioViewModel
            {
                Nome = meta.Nome,
                ValorObjetivo = meta.ValorObjetivo
            };

            ViewData["Id"] = id;

            return View(formulario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(long id, MetaFormularioViewModel formulario)
        {
            HttpResponseMessage resposta = await api.PutAsJsonAsync($"api/metas/{id}", formulario);

            if (!resposta.IsSuccessStatusCode)
            {
                ViewData["Erro"] = await LerMensagemErro(resposta, "Não foi possível atualizar a meta.");
                ViewData["Id"] = id;
                return View(formulario);
            }

            TempData["Sucesso"] = "Meta atualizada com sucesso.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> EditarParcial(long id)
        {
            MetaViewModel? meta = await BuscarMeta(id);

            if (meta == null)
            {
                return RedirectToAction(nameof(Index));
            }

            ViewData["Id"] = id;
            ViewData["NomeAtual"] = meta.Nome;
            ViewData["ValorAtual"] = meta.ValorObjetivo.ToString("N2");

            return View(new MetaParcialFormularioViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarParcial(long id, MetaParcialFormularioViewModel formulario)
        {
            if (string.IsNullOrWhiteSpace(formulario.Nome))
            {
                formulario.Nome = null;
            }

            HttpResponseMessage resposta = await api.PatchAsync($"api/metas/{id}", JsonContent.Create(formulario));

            if (!resposta.IsSuccessStatusCode)
            {
                TempData["Erro"] = await LerMensagemErro(resposta, "Não foi possível atualizar a meta.");
                return RedirectToAction(nameof(EditarParcial), new { id });
            }

            TempData["Sucesso"] = "Meta atualizada parcialmente com sucesso.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(long id)
        {
            HttpResponseMessage resposta = await api.DeleteAsync($"api/metas/{id}");

            if (!resposta.IsSuccessStatusCode)
            {
                TempData["Erro"] = await LerMensagemErro(resposta, "Não foi possível excluir a meta.");
            }
            else
            {
                TempData["Sucesso"] = "Meta excluída com sucesso.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<MetaViewModel?> BuscarMeta(long id)
        {
            HttpResponseMessage resposta = await api.GetAsync($"api/metas/{id}");

            if (!resposta.IsSuccessStatusCode)
            {
                TempData["Erro"] = await LerMensagemErro(resposta, "Meta não encontrada.");
                return null;
            }

            RespostaApi<MetaViewModel>? conteudo = await resposta.Content.ReadFromJsonAsync<RespostaApi<MetaViewModel>>();

            return conteudo?.Dados;
        }

        private async Task CarregarUsuarios()
        {
            RespostaApi<List<UsuarioViewModel>>? resposta = await api.GetFromJsonAsync<RespostaApi<List<UsuarioViewModel>>>("api/usuarios");
            List<UsuarioViewModel> usuarios = resposta?.Dados ?? new List<UsuarioViewModel>();

            ViewData["Usuarios"] = new SelectList(usuarios, "Id", "Nome");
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