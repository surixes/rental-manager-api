using rental_manager.dto;
using rental_manager.dto.request;
using rental_manager.dto.response;
using rental_manager.interfaces;

namespace rental_manager.api;

public static class PaymentsEndpoints
{
    public static RouteGroupBuilder MapPaymentsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/payments").WithTags("Payments");

        group.MapGet("/", async (IPaymentService payments, IMapper mapper) =>
            {
                var result = await payments.GetAllAsync();
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить список платежей")
            .Produces<IEnumerable<PaymentResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{paymentId:guid}", async (Guid paymentId, IPaymentService payments, IMapper mapper) =>
            {
                var payment = await payments.GetByIdAsync(paymentId);
                return payment is null
                    ? Results.NotFound(new ErrorResponse { Message = "Платеж не найден." })
                    : Results.Ok(mapper.Map(payment));
            })
            .WithSummary("Получить платеж по идентификатору")
            .Produces<PaymentResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/{paymentId:guid}/pay", async (Guid paymentId, PayPaymentRequest request, IPaymentService payments, IMapper mapper) =>
            {
                try
                {
                    var payment = await payments.PayAsync(paymentId, request);
                    return payment is null
                        ? Results.NotFound(new ErrorResponse { Message = "Платеж не найден." })
                        : Results.Ok(mapper.Map(payment));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Внести платеж")
            .WithDescription("Частично или полностью оплачивает аренду. При полной оплате платеж получает статус Paid.")
            .Produces<PaymentResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
