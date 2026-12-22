using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet("subscriptions")]
    [ProducesResponseType(typeof(Subscriptions), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> GetSubscriptions()
    {
        var response = await _productService.GetSubscriptions();
        return Ok(response);
    }

    [HttpGet("{productId}/relatedsub")]
    [ProducesResponseType(typeof(Subscription), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> GetRelatedSubscription([FromRoute] Guid productId)
    {
        var response = await _productService.GetRelatedSubscription(productId);
        return Ok(response);
    }

    [HttpGet("virtualmachines")]
    [ProducesResponseType(typeof(VirtualMachines), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> GetVirtualMachines()
    {
        var response = await _productService.GetVirtualMachines();
        return Ok(response);
    }

    [HttpGet("virtualmachines/{productId}")]
    [ProducesResponseType(typeof(VirtualMachine), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> GetVirtualMachine([FromRoute] Guid productId)
    {
        var response = await _productService.GetVirtualMachine(productId);
        return Ok(response);
    }

    /// <summary>Limits, unit prices and product details for the custom server builder.</summary>
    [HttpGet("customvm")]
    [ProducesResponseType(typeof(CustomVmOptions), (int)HttpStatusCode.OK)]
    public IActionResult GetCustomVmOptions()
    {
        return Ok(_productService.GetCustomVmOptions());
    }

    /// <summary>
    /// Validates a configuration and prices it. Always returns 200: an invalid
    /// configuration comes back with IsValid = false and per-field Errors.
    /// </summary>
    [HttpPost("customvm/quote")]
    [ProducesResponseType(typeof(CustomVmQuote), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> QuoteCustomVm([FromBody] CustomVmConfiguration configuration, CancellationToken cancellationToken)
    {
        var quote = await _productService.QuoteCustomVm(configuration, cancellationToken);
        return Ok(quote);
    }
}
