namespace ShopVegetable.Areas.Admin.DTO
{
    public class OrderDto
    {
        public int OrderId { get; set; }

        public int CustomerId { get; set; }

        public int? ContactId { get; set; }

        public DateTime OrderDate { get; set; }

        public DateTime? RequiredDate { get; set; }

        public DateTime? DeliveryDate { get; set; }

        public string PaymentMethod { get; set; } = null!;

        public string ShippingMethod { get; set; } = null!;

        public double ShippingFee { get; set; }

        public int StatusId { get; set; }

        public int EmployeeId { get; set; }

        public string? Note { get; set; }


        public int? VoucherId { get; set; }

        public int? ShipperId { get; set; }


    }
}
