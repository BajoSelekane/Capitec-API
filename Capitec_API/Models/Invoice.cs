namespace Capitec_API.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        public required string CustomerName { get; set; }
        public DateTime InvoiceDate { get; set; }
        public List<InvoiceItem> Items { get; set; }
        public decimal TotalAmount => Items?.Sum(item => item.Total) ?? 0;
    }
}