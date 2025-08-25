namespace InventoryAPI.Dtos
{
    public class ProductDto : CreateProductDto
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
