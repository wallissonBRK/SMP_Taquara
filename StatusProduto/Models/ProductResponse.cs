namespace StatusProduto.Models
{
    public class ProductResponse
    {
        public bool Sucess { get; set; } = false;
        public string Nome { get; set; } = "";
        public object? Data { get; set; }
    }
}
