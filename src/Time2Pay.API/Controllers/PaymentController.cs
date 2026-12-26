using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Time2Pay.BLL.Services.Interfaces;
using Time2Pay.BLL.Utils;
using Time2Pay.DTO.Common;
using Time2Pay.DTO.Payments;
using Time2Pay.Shared;

namespace Time2Pay.API.Controllers;

[Authorize]
[Route(Constants.RoutePayments)]
public class PaymentController : BaseController
{
    private readonly IPaymentService _paymentService;

    public PaymentController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PaymentModel>> Get(string employmentId, string id,
        CancellationToken cancellationToken)
    {
        var result = await _paymentService.GetByIdAsync(UserId, employmentId, id, cancellationToken);
        return result.Match(model => Ok(model), ToProblem);
    }

    [HttpGet]
    public async Task<ActionResult<PaginationResult<PaymentModel>>> GetCollection(string employmentId,
        [FromQuery] CommonQueryParameters query,
        CancellationToken cancellationToken)
    {
        var result = await _paymentService.GetAsync(UserId, employmentId, query, cancellationToken);
        return result.Match(models => Ok(models), ToProblem);
    }

    [HttpPost]
    public async Task<ActionResult<PaymentModel>> Create(string employmentId, CreatePaymentModel request,
        CancellationToken cancellationToken)
    {
        var result = await _paymentService.CreateAsync(UserId, employmentId, request, cancellationToken);
        return result.Match(model => CreatedAtAction(nameof(Get), new
                {
                    employmentId = model.EmploymentId,
                    id = model.Id
                },
                model),
            ToProblem);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(string employmentId, string id, UpdatePaymentModel request,
        CancellationToken cancellationToken)
    {
        var result = await _paymentService.UpdateAsync(UserId, employmentId, id, request, cancellationToken);
        return result.Match(NoContent, ToProblem);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(string employmentId, string id, CancellationToken cancellationToken)
    {
        var result = await _paymentService.DeleteAsync(UserId, employmentId, id, cancellationToken);
        return result.Match(NoContent, ToProblem);
    }
}
