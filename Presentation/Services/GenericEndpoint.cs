using Presentation.Models.Dto;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Presentation.Services;

public static class GenericEndpointService
{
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

    public static async Task<string> GenericGetEndpoint(string UrlEndpoint, HttpClient httpClient)
    {
        // Recupera o token JWT do armazenamento seguro
        var token = await SecureStorage.Default.GetAsync("jwt_token");

        if (string.IsNullOrEmpty(token))
        {
            Console.WriteLine("Token JWT não encontrado.");
            return string.Empty;
        }

        try
        {
            // Configura o cabeçalho de autorização com o token
            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            // Envia a requisição POST
            var response = await httpClient.GetStringAsync(UrlEndpoint);

            // Retorna true se a resposta for sucesso (status 2xx)
            if (!string.IsNullOrEmpty(response))
            {
                Console.WriteLine("Requisição bem-sucedida.");
                return response;
            }

            Console.WriteLine($"Erro na requisição: {!string.IsNullOrEmpty(response)}");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Erro ao enviar a requisição: {ex.Message}");
        }

        return string.Empty;
    }

    public static async Task<BatchModel?> GenericBatchEndpoint(Object obj, string UrlEndpoint, HttpClient httpClient)
    {
        // Recupera o token JWT do armazenamento seguro
        var token = await SecureStorage.Default.GetAsync("jwt_token");

        if (string.IsNullOrEmpty(token))
        {
            Console.WriteLine("Token JWT não encontrado.");
            return null;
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
                var responseContent = await response.Content.ReadAsStringAsync();

                // Desserializa o conteúdo da resposta para o modelo BatchModel
                var batchModel = JsonSerializer.Deserialize<BatchModel>(responseContent, options);

                return batchModel;
            }
            // Tenta obter detalhes do erro do conteúdo da resposta
            if (response.Content != null)
            {
                var errorContent = await response.Content.ReadAsStringAsync();

                return null;
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Erro ao enviar a requisição: {ex.Message}");
            return null;
        }
        return null;
    }
}

