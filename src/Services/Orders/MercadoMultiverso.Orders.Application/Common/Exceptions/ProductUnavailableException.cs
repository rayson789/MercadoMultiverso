namespace MercadoMultiverso.Orders.Application.Common.Exceptions;

public sealed class ProductUnavailableException : Exception
{
    public ProductUnavailableException(Guid productId)
        : base($"Product '{productId}' is not available.")
    {
    }
}
