using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Presentation.Services;

public static class GenericEndpointService
{
    public static async Task<bool> GenericEndpointObject(Object obj, string UrlEndpoint, HttpClient httpClient)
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

            // Envia a requisição POST
            var response = await httpClient.PostAsync(UrlEndpoint, jsonContent);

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

    public static async Task<bool> GenericPutEndpointObject(Object obj, string UrlEndpoint, HttpClient httpClient)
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

            // Envia a requisição POST
            var response = await httpClient.PutAsync(UrlEndpoint, jsonContent);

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

    public static async Task<bool> GenericMatchingEndpoint(Object obj, string UrlEndpoint, HttpClient httpClient, string product)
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

