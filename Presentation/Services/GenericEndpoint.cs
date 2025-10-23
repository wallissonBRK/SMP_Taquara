using Presentation.Models.Dto;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Presentation.Services;

public static class GenericEndpointService
{
    public static async Task<RequestResponse> GenericGetEndpoint(string url, HttpClient httpClient)
    {
        var requestResponse = new RequestResponse();
        var token = await SecureStorage.Default.GetAsync("jwt_token");
        if (string.IsNullOrEmpty(token))
        {
            requestResponse.Message = "Token JWT não encontrado.";
            return requestResponse;
        }
        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        try
        {
            // Faz a requisição GET
            var response = await httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                requestResponse.Success = true;
                requestResponse.Data = await response.Content.ReadAsStringAsync();
                requestResponse.Message = "Requisição bem-sucedida.";
            }
            else
            {
                requestResponse.Message = $"Erro {response.StatusCode}";
                requestResponse.Data = await response.Content.ReadAsStringAsync();
            }
        }
        catch (HttpRequestException ex)
        {
            requestResponse.Message = ex.Message;
        }

        return requestResponse;
    }

    public static async Task<RequestResponse> GenericEndpointObject(Object obj, string UrlEndpoint, HttpClient httpClient)
    {
        var requestResponse = new RequestResponse();
        // Recupera o token JWT do armazenamento seguro
        var token = await SecureStorage.Default.GetAsync("jwt_token");

        if (string.IsNullOrEmpty(token))
        {
            Console.WriteLine("Token JWT não encontrado.");
            requestResponse.Message = "Token JWT não encontrado.";
            return requestResponse;
        }

        // Configura o conteúdo da requisição
        var requestData = new { obj };

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var jsonContent = new StringContent(
            JsonSerializer.Serialize(obj, options),
            Encoding.UTF8,
            "application/json"
        );

        try
        {
            // Configura o cabeçalho de autorização com o token
            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            // Envia a requisição POST
            var response = await httpClient.PostAsync(UrlEndpoint, jsonContent);

            // Retorna true se a resposta for sucesso (status 2xx)
            if (response.IsSuccessStatusCode)
            {
                requestResponse.Success = true;
                requestResponse.Message = "Requisição bem-sucedida.";
                requestResponse.Data = await response.Content.ReadAsStringAsync(); // Caso haja dados
                return requestResponse;
            }

            // Tenta obter detalhes do erro do conteúdo da resposta
            if (response.Content != null)
            {
                var errorContent = await response.Content.ReadAsStringAsync();

                try
                {
                    // Desserializa a mensagem de erro se estiver no formato JSON
                    var errorDetails = JsonSerializer.Deserialize<Dictionary<string, string>>(errorContent);
                    if (errorDetails != null && errorDetails.ContainsKey("message"))
                    {
                        requestResponse.Message += $"{errorDetails["message"]}";
                    }
                }
                catch (JsonException)
                {
                    // Se o conteúdo não for JSON válido, inclui o texto bruto como detalhe
                    requestResponse.Message += $"\nConteúdo do erro: {errorContent}";
                }
            }

            return requestResponse;
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Erro ao enviar a requisição: {ex.Message}");
            requestResponse.Message = ex.Message;
        }

        return requestResponse;
    }

    public static async Task<RequestResponse> GenericPutEndpointObject(Object obj, string UrlEndpoint, HttpClient httpClient)
    {
        var requestResponse = new RequestResponse();
        // Recupera o token JWT do armazenamento seguro
        var token = await SecureStorage.Default.GetAsync("jwt_token");

        if (string.IsNullOrEmpty(token))
        {
            Console.WriteLine("Token JWT não encontrado.");
            requestResponse.Message = "Token JWT não encontrado.";

            return requestResponse;
        }

        // Configura o conteúdo da requisição
        var requestData = new { obj };

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var jsonContent = new StringContent(
            JsonSerializer.Serialize(obj, options),
            Encoding.UTF8,
            "application/json"
        );

        try
        {
            // Configura o cabeçalho de autorização com o token
            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            // Envia a requisição POST
            var response = await httpClient.PutAsync(UrlEndpoint, jsonContent);

            // Retorna true se a resposta for sucesso (status 2xx)
            if (response.IsSuccessStatusCode)
            {
                requestResponse.Success = true;
                requestResponse.Message = "Requisição bem-sucedida.";
                requestResponse.Data = await response.Content.ReadAsStringAsync(); // Caso haja dados
                return requestResponse;
            }

            // Tenta obter detalhes do erro do conteúdo da resposta
            if (response.Content != null)
            {
                var errorContent = await response.Content.ReadAsStringAsync();

                try
                {
                    // Desserializa a mensagem de erro se estiver no formato JSON
                    var errorDetails = JsonSerializer.Deserialize<Dictionary<string, string>>(errorContent);
                    if (errorDetails != null && errorDetails.ContainsKey("message"))
                    {
                        requestResponse.Message += $"{errorDetails["message"]}";
                    }
                }
                catch (JsonException)
                {
                    // Se o conteúdo não for JSON válido, inclui o texto bruto como detalhe
                    requestResponse.Message += $"\nConteúdo do erro: {errorContent}";
                }
            }

            return requestResponse;
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Erro ao enviar a requisição: {ex.Message}");
            requestResponse.Message = ex.Message;
        }

        return requestResponse;
    }

    public static async Task<RequestResponse> GenericMatchingEndpoint(Object obj, string UrlEndpoint, HttpClient httpClient, string product)
    {
        var requestResponse = new RequestResponse();
        // Recupera o token JWT do armazenamento seguro
        var token = await SecureStorage.Default.GetAsync("jwt_token");

        if (string.IsNullOrEmpty(token))
        {
            Console.WriteLine("Token JWT não encontrado.");
            requestResponse.Message = "Token JWT não encontrado.";
            return requestResponse;
        }

        // Configura o conteúdo da requisição
        var requestData = new { obj };

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var jsonContent = new StringContent(
            JsonSerializer.Serialize(obj, options),
            Encoding.UTF8,
            "application/json"
        );

        try
        {
            // Configura o cabeçalho de autorização com o token
            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            product = product[..1].ToUpper();

            switch (product)
            {
                case "T": UrlEndpoint += "Trafo"; break;
                case "E": UrlEndpoint += "EPM"; break;
                case "0": UrlEndpoint += "Product"; break;
            }

            // Envia a requisição POST
            var response = await httpClient.PutAsync(UrlEndpoint, jsonContent);

            // Retorna true se a resposta for sucesso (status 2xx)
            if (response.IsSuccessStatusCode)
            {
                requestResponse.Success = true;
                requestResponse.Message = "Requisição bem-sucedida.";
                requestResponse.Data = await response.Content.ReadAsStringAsync(); // Caso haja dados
                return requestResponse;
            }

            // Tenta obter detalhes do erro do conteúdo da resposta
            if (response.Content != null)
            {
                var errorContent = await response.Content.ReadAsStringAsync();

                try
                {
                    // Desserializa a mensagem de erro se estiver no formato JSON
                    var errorDetails = JsonSerializer.Deserialize<Dictionary<string, string>>(errorContent);
                    if (errorDetails != null && errorDetails.ContainsKey("message"))
                    {
                        requestResponse.Message += $"{errorDetails["message"]}";
                    }
                }
                catch (JsonException)
                {
                    // Se o conteúdo não for JSON válido, inclui o texto bruto como detalhe
                    requestResponse.Message += $"\nConteúdo do erro: {errorContent}";
                }
            }

            return requestResponse;
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Erro ao enviar a requisição: {ex.Message}");
            requestResponse.Message = ex.Message;
        }

        return requestResponse;
    }

    public static async Task<bool> GenericEndpointPrinter(Object obj, string printerName, string UrlEndpoint, HttpClient httpClient)
    {
        // Recupera o token JWT do armazenamento seguro
        var token = await SecureStorage.Default.GetAsync("jwt_token");

        if (string.IsNullOrEmpty(token))
        {
            Console.WriteLine("Token JWT não encontrado.");
            return false;
        }

        // Configura o conteúdo da requisição
        var requestData = new { obj };

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var jsonContent = new StringContent(
            JsonSerializer.Serialize(obj, options),
            Encoding.UTF8,
            "application/json"
        );

        try
        {
            // Configura o cabeçalho de autorização com o token
            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            // Codifica o nome da impressora para uso seguro na URL
            var encodedPrinterName = Uri.EscapeDataString(printerName);


            // Envia a requisição POST
            var response = await httpClient.PostAsync(UrlEndpoint + "?printerName=" + encodedPrinterName, jsonContent);

            // Retorna true se a resposta for sucesso (status 2xx)
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("Requisição bem-sucedida.");
                return true;
            }

            Console.WriteLine($"Erro na requisição: {response.StatusCode}");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Erro ao enviar a requisição: {ex.Message}");
        }

        return false;
    }
}

