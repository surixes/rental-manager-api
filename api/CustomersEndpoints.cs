using rental_manager.dto;
using rental_manager.dto.request;
using rental_manager.dto.response;
using rental_manager.interfaces;

namespace rental_manager.api;

public static class CustomersEndpoints
{
    public static RouteGroupBuilder MapCustomersEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/customers").WithTags("Customers");

        group.MapGet("/", async (ICustomerService customers, IMapper mapper) =>
            {
                var result = await customers.GetAllAsync();
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить список арендаторов")
            .Produces<IEnumerable<CustomerResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{customerId:guid}", async (Guid customerId, ICustomerService customers, IMapper mapper) =>
            {
                var customer = await customers.GetByIdAsync(customerId);
                return customer is null
                    ? Results.NotFound(new ErrorResponse { Message = "Арендатор не найден." })
                    : Results.Ok(mapper.Map(customer));
            })
            .WithSummary("Получить арендатора по идентификатору")
            .Produces<CustomerResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapGet("/{customerId:guid}/rental-history", async (Guid customerId, ICustomerService customers, IRentalService rentals, IMapper mapper) =>
            {
                var customer = await customers.GetByIdAsync(customerId);
                if (customer is null)
                {
                    return Results.NotFound(new ErrorResponse { Message = "Арендатор не найден." });
                }

                var history = await rentals.GetCustomerHistoryAsync(customerId);
                return Results.Ok(history.Select(mapper.Map));
            })
            .WithSummary("Получить историю аренды арендатора")
            .Produces<IEnumerable<RentalResponse>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateCustomerRequest request, ICustomerService customers, IMapper mapper) =>
            {
                try
                {
                    var customer = await customers.CreateAsync(request);
                    return Results.Created($"/api/customers/{customer.Id}", mapper.Map(customer));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Создать арендатора")
            .Produces<CustomerResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{customerId:guid}", async (Guid customerId, UpdateCustomerRequest request, ICustomerService customers, IMapper mapper) =>
            {
                try
                {
                    var customer = await customers.UpdateAsync(customerId, request);
                    return customer is null
                        ? Results.NotFound(new ErrorResponse { Message = "Арендатор не найден." })
                        : Results.Ok(mapper.Map(customer));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Изменить арендатора")
            .Produces<CustomerResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{customerId:guid}", async (Guid customerId, ICustomerService customers) =>
            {
                try
                {
                    var deleted = await customers.DeleteAsync(customerId);
                    return deleted
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse { Message = "Арендатор не найден." });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Удалить арендатора")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
