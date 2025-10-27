using Presentation.Models.Dto;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Presentation.Services;

public static class GenericEndpointService
{
    public static async Task<RequestResponse<T>> GenericEndpointAsync<T>(
    object obj,
    string urlEndpoint,
    HttpClient httpClient)
    {
        var response = new RequestResponse<T>();

        // Recupera o token JWT
        var token = await SecureStorage.Default.GetAsync("jwt_token");
        if (string.IsNullOrEmpty(token))
        {
            response.Message = "Token JWT não encontrado.";
            return response;
        }

        // Configura serialização (camelCase)
        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        var json = JsonSerializer.Serialize(obj, jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var httpResponse = await httpClient.PostAsync(urlEndpoint, content);

            if (httpResponse.IsSuccessStatusCode)
            {
                var responseBody = await httpResponse.Content.ReadAsStringAsync();

                // Tenta deserializar a resposta para T
                try
                {
                    var data = JsonSerializer.Deserialize<T>(responseBody, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return new RequestResponse<T>
                    {
                        Success = true,
                        Message = "Requisição bem-sucedida.",
                        Data = data
                    };
                }
                catch (JsonException ex)
                {
                    return new RequestResponse<T>
                    {
                        Success = false,
                        Message = $"Erro ao desserializar resposta: {ex.Message}",
                        Data = default
                    };
                }
            }
            else
            {
                // Trata resposta de erro
                string errorMessage = $"Erro HTTP: {(int)httpResponse.StatusCode} - {httpResponse.ReasonPhrase}";

                if (httpResponse.Content != null)
                {
                    var errorContent = await httpResponse.Content.ReadAsStringAsync();
                    try
                    {
                        // Tenta interpretar como JSON com campo "message"
                        using var doc = JsonDocument.Parse(errorContent);
                        if (doc.RootElement.TryGetProperty("message", out var messageElement))
                        {
                            errorMessage = messageElement.GetString() ?? errorMessage;
                        }
                        else if (doc.RootElement.TryGetProperty("Message", out var messageElement2))
                        {
                            errorMessage = messageElement2.GetString() ?? errorMessage;
                        }
                    }
                    catch (JsonException)
                    {
                        // Se não for JSON válido, usa o conteúdo bruto
                        errorMessage += $"\nDetalhes: {errorContent}";
                    }
                }

                return new RequestResponse<T>
                {
                    Success = false,
                    Message = errorMessage,
                    Data = default
                };
            }
        }
        catch (HttpRequestException ex)
        {
            return new RequestResponse<T>
            {
                Success = false,
                Message = $"Falha na requisição: {ex.Message}",
                Data = default
            };
        }
        catch (Exception ex)
        {
            return new RequestResponse<T>
            {
                Success = false,
                Message = $"Erro inesperado: {ex.Message}",
                Data = default
            };
        }
    }

    public static async Task<RequestResponse<T>> GenericPutEndpointAsync<T>(Object obj, string UrlEndpoint, HttpClient httpClient)
    {
        var requestResponse = new RequestResponse<T>();
        // Recupera o token JWT do armazenamento seguro
        var token = await SecureStorage.Default.GetAsync("jwt_token");

        if (string.IsNullOrEmpty(token))
        {
            Console.WriteLine("Token JWT não encontrado.");
            requestResponse.Message = "Token JWT não encontrado.";

            return requestResponse;
        }

        // Configura o conteúdo da requisição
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

            // Envia a requisição PUT
            var httpResponse = await httpClient.PutAsync(UrlEndpoint, jsonContent);

            var responseBody = await httpResponse.Content.ReadAsStringAsync();
            
            if (httpResponse.IsSuccessStatusCode)
            {
                // Tenta deserializar a resposta para T
                try
                {
                    var data = JsonSerializer.Deserialize<T>(responseBody, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return new RequestResponse<T>
                    {
                        Success = true,
                        Message = "Requisição bem-sucedida.",
                        Data = data
                    };
                }
                catch (JsonException ex)
                {
                    return new RequestResponse<T>
                    {
                        Success = false,
                        Message = $"Erro ao desserializar resposta: {ex.Message}",
                        Data = default
                    };
                }
            }
            else
            {
                // Trata resposta de erro
                string errorMessage = $"Erro HTTP: {(int)httpResponse.StatusCode} - {httpResponse.ReasonPhrase}";

                if (httpResponse.Content != null)
                {
                    var errorContent = await httpResponse.Content.ReadAsStringAsync();
                    try
                    {
                        // Tenta interpretar como JSON com campo "message"
                        using var doc = JsonDocument.Parse(errorContent);
                        if (doc.RootElement.TryGetProperty("message", out var messageElement))
                        {
                            errorMessage = messageElement.GetString() ?? errorMessage;
                        }
                        else if (doc.RootElement.TryGetProperty("Message", out var messageElement2))
                        {
                            errorMessage = messageElement2.GetString() ?? errorMessage;
                        }
                    }
                    catch (JsonException)
                    {
                        // Se não for JSON válido, usa o conteúdo bruto
                        errorMessage += $"\nDetalhes: {errorContent}";
                    }
                }

                return new RequestResponse<T>
                {
                    Success = false,
                    Message = errorMessage,
                    Data = default
                };
            }
        }
        catch (HttpRequestException ex)
        {
            return new RequestResponse<T>
            {
                Success = false,
                Message = $"Falha na requisição: {ex.Message}",
                Data = default
            };
        }
        catch (Exception ex)
        {
            return new RequestResponse<T>
            {
                Success = false,
                Message = $"Erro inesperado: {ex.Message}",
                Data = default
            };
        }
    }

    public static async Task<RequestResponse<T>> GenericMatchingEndpointAsync<T>(Object obj, string UrlEndpoint, HttpClient httpClient, string product)
    {
        var requestResponse = new RequestResponse<T>();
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
            var httpResponse = await httpClient.PutAsync(UrlEndpoint, jsonContent);

            var responseBody = await httpResponse.Content.ReadAsStringAsync();

            if (httpResponse.IsSuccessStatusCode)
            {
                // Tenta deserializar a resposta para T
                try
                {
                    var data = JsonSerializer.Deserialize<T>(responseBody, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return new RequestResponse<T>
                    {
                        Success = true,
                        Message = "Requisição bem-sucedida.",
                        Data = data
                    };
                }
                catch (JsonException ex)
                {
                    return new RequestResponse<T>
                    {
                        Success = false,
                        Message = $"Erro ao desserializar resposta: {ex.Message}",
                        Data = default
                    };
                }
            }
            else
            {
                // Trata resposta de erro
                string errorMessage = $"Erro HTTP: {(int)httpResponse.StatusCode} - {httpResponse.ReasonPhrase}";

                if (httpResponse.Content != null)
                {
                    var errorContent = await httpResponse.Content.ReadAsStringAsync();
                    try
                    {
                        // Tenta interpretar como JSON com campo "message"
                        using var doc = JsonDocument.Parse(errorContent);
                        if (doc.RootElement.TryGetProperty("message", out var messageElement))
                        {
                            errorMessage = messageElement.GetString() ?? errorMessage;
                        }
                        else if (doc.RootElement.TryGetProperty("Message", out var messageElement2))
                        {
                            errorMessage = messageElement2.GetString() ?? errorMessage;
                        }
                    }
                    catch (JsonException)
                    {
                        // Se não for JSON válido, usa o conteúdo bruto
                        errorMessage += $"\nDetalhes: {errorContent}";
                    }
                }

                return new RequestResponse<T>
                {
                    Success = false,
                    Message = errorMessage,
                    Data = default
                };
            }
        }
        catch (HttpRequestException ex)
        {
            return new RequestResponse<T>
            {
                Success = false,
                Message = $"Falha na requisição: {ex.Message}",
                Data = default
            };
        }
        catch (Exception ex)
        {
            return new RequestResponse<T>
            {
                Success = false,
                Message = $"Erro inesperado: {ex.Message}",
                Data = default
            };
        }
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

