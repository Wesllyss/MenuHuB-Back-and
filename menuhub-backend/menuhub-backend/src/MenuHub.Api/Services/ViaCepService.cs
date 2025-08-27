using System.Text.Json;

namespace MenuHub.Api.Services;

public record CepResponse(string cep, string logradouro, string bairro, string localidade, string uf, bool erro);

public class ViaCepService(HttpClient http)
{
    public async Task<CepResponse?> GetAsync(string cep)
    {
        var res = await http.GetAsync($"https://viacep.com.br/ws/{cep}/json/");
        if (!res.IsSuccessStatusCode) return null;
        var json = await res.Content.ReadAsStringAsync();
        var parsed = JsonSerializer.Deserialize<CepResponse>(json, new JsonSerializerOptions{ PropertyNameCaseInsensitive = true });
        return parsed;
    }
}
