namespace ShopVegetable.Areas.Admin.DTO
{
    public class InventoryDto
    {
        public int InventoryId { get; set; }

        public int ProductId { get; set; }

        public int QuantityInStock { get; set; }

        public string? WarehouseLocation { get; set; }

    }
}
