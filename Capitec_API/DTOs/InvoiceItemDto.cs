namespace Capitec_API.DTOs
{
    public class InvoiceItemDto
    {
        public required string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
