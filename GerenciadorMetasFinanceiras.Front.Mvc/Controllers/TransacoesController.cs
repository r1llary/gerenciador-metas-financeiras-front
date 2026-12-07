using System.Text.Json;
using GerenciadorMetasFinanceiras.Front.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GerenciadorMetasFinanceiras.Front.Mvc.Controllers
{
    public class TransacoesController : Controller
    {
        private readonly HttpClient api;

        public TransacoesController(IHttpClientFactory fabricaHttp)
        {
            api = fabricaHttp.CreateClient("Api");
        }

        [HttpGet]
        public async Task<IActionResult> Index(long? metaId)
        {
            RespostaApi<List<MetaViewModel>>? respostaMetas = await api.GetFromJsonAsync<RespostaApi<List<MetaViewModel>>>("api/metas");
            List<MetaViewModel> metas = respostaMetas?.Dados ?? new List<MetaViewModel>();

            ViewData["Metas"] = new SelectList(metas, "Id", "Nome", metaId);
            ViewData["MetaId"] = metaId;

            List<TransacaoViewModel> transacoes = new List<TransacaoViewModel>();

            if (metaId.HasValue)
            {
                MetaViewModel? metaSelecionada = metas.FirstOrDefault(meta => meta.Id == metaId.Value);
                ViewData["MetaSelecionada"] = metaSelecionada;

                HttpResponseMessage resposta = await api.GetAsync($"api/metas/{metaId}/transacoes");

                if (resposta.IsSuccessStatusCode)
                {
                    RespostaApi<List<TransacaoViewModel>>? conteudo = await resposta.Content.ReadFromJsonAsync<RespostaApi<List<TransacaoViewModel>>>();
                    transacoes = conteudo?.Dados ?? new List<TransacaoViewModel>();
                }
                else
                {
                    ViewData["Erro"] = await LerMensagemErro(resposta, "Não foi possível listar as transações.");
                }
            }

            return View(transacoes);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(long metaId, TransacaoFormularioViewModel formulario)
        {
            HttpResponseMessage resposta = await api.PostAsJsonAsync($"api/metas/{metaId}/transacoes", formulario);

            if (!resposta.IsSuccessStatusCode)
            {
                TempData["Erro"] = await LerMensagemErro(resposta, "Não foi possível registrar a transação.");
            }
            else
            {
                TempData["Sucesso"] = "Transação registrada com sucesso.";
            }

            return RedirectToAction(nameof(Index), new { metaId });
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