using Capitec_API.Commands;
using Dapper;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Capitec_API.Handlers
{
    

    public class CreateInvoiceCommandHandler : IRequestHandler<CreateInvoiceCommand, int>
    {
        private readonly string _connectionString;
        private readonly ILogger<CreateInvoiceCommandHandler> _logger;

        public CreateInvoiceCommandHandler(IConfiguration configuration, ILogger<CreateInvoiceCommandHandler> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _logger = logger;
        }

        public async Task<int> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Creating invoice for customer: {CustomerName}", request.CustomerName);

            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(request.CustomerName))
                {
                    _logger.LogWarning("Invalid customer name provided.");
                    throw new ArgumentException("Customer name is required.");
                }
                if (!request.Items.Any())
                {
                    _logger.LogWarning("No items provided for invoice.");
                    throw new ArgumentException("At least one item is required.");
                }

                // Create XML for items
                var itemsXml = new XElement("Items",
                    request.Items.Select(item => new XElement("Item",
                        new XElement("ProductName", item.ProductName),
                        new XElement("Quantity", item.Quantity),
                        new XElement("UnitPrice", item.UnitPrice))));

                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync(cancellationToken);
                    var newInvoiceId = await connection.ExecuteScalarAsync<int>(
                        "sp_CreateInvoice",
                        new
                        {
                            CustomerName = request.CustomerName,
                            InvoiceDate = request.InvoiceDate,
                            ItemsXml = itemsXml.ToString(),
                            NewInvoiceId = 0
                        },
                        commandType: System.Data.CommandType.StoredProcedure);

                    _logger.LogInformation("Invoice created successfully with ID: {InvoiceId}", newInvoiceId);
                    return newInvoiceId;
                }
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error while creating invoice for customer: {CustomerName}", request.CustomerName);
                throw new Exception($"Database error: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating invoice for customer: {CustomerName}", request.CustomerName);
                throw new Exception($"Error creating invoice: {ex.Message}", ex);
            }
        }
    }
}
