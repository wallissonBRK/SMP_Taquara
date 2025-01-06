namespace Presentation.Models.Dto;

public class RequestResponse
{
    public bool Success { get; set; } = false;
    public string Message { get; set; } = string.Empty;
    public object Data { get; set; } = new object();
}
