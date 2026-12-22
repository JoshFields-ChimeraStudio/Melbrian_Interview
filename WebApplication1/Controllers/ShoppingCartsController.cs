using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("[controller]")]
public class ShoppingCartsController : ControllerBase
{
    private readonly IShoppingCartService _cartService;

    public ShoppingCartsController(IShoppingCartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet("{userId}")]
    [ProducesResponseType(typeof(ShoppingCart), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> GetShoppingCart([FromRoute] Guid userId)
    {
        var response = await _cartService.GetShoppingCart(userId);
        return Ok(response);
    }

    [HttpPost("{cartId}/items")]
    [ProducesResponseType(typeof(ShoppingCart), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> AddItem([FromRoute] Guid cartId, [FromBody] ItemsDTO cartItems, CancellationToken cancellationToken)
    {
        try
        {
            var cart = await _cartService.AddItems(cartId, cartItems, cancellationToken);
            return Ok(cart);
        }
        catch (CartValidationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{cartId}/items/{itemId}")]
    [ProducesResponseType(typeof(ShoppingCart), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> UpdateItem([FromRoute] Guid cartId, [FromRoute] Guid itemId, [FromBody] Item item)
    {
        var cart = await _cartService.UpdateItem(cartId, itemId, item);
        return Ok(cart);
    }

    [HttpDelete("{cartId}/items/{itemId}")]
    [ProducesResponseType(typeof(ShoppingCart), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> RemoveItem([FromRoute] Guid cartId, [FromRoute] Guid itemId)
    {
        var cart = await _cartService.RemoveItem(cartId, itemId);
        return Ok(cart);
    }

    [HttpDelete("{cartId}/items")]
    [ProducesResponseType(typeof(ShoppingCart), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> ClearCart([FromRoute] Guid cartId)
    {
        var cart = await _cartService.ClearCart(cartId);
        return Ok(cart);
    }
}

