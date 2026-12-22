namespace WebApplication1.Services;

/// <summary>
/// Thrown when an item cannot be added to a cart (for example an invalid custom server).
/// The controller turns it into a 400 Bad Request.
/// </summary>
public class CartValidationException : Exception
{
    public CartValidationException(string message) : base(message) { }
}
