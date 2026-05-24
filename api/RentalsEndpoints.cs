using rental_manager.dto;
using rental_manager.dto.request;
using rental_manager.dto.response;
using rental_manager.interfaces;

namespace rental_manager.api;

public static class RentalsEndpoints
{
    public static RouteGroupBuilder MapRentalsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/rentals").WithTags("Rentals");

        group.MapGet("/", async (IRentalService rentals, IMapper mapper) =>
            {
                var result = await rentals.GetAllAsync();
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить список аренд")
            .Produces<IEnumerable<RentalResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{rentalId:guid}", async (Guid rentalId, IRentalService rentals, IMapper mapper) =>
            {
                var rental = await rentals.GetByIdAsync(rentalId);
                return rental is null
                    ? Results.NotFound(new ErrorResponse { Message = "Аренда не найдена." })
                    : Results.Ok(mapper.Map(rental));
            })
            .WithSummary("Получить аренду по идентификатору")
            .Produces<RentalResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateRentalRequest request, IRentalService rentals, IMapper mapper) =>
            {
                try
                {
                    var rental = await rentals.CreateAsync(request);
                    return Results.Created($"/api/rentals/{rental.Id}", mapper.Map(rental));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Создать аренду оборудования")
            .WithDescription("Проверяет арендатора и оборудование, списывает доступный остаток, считает дни, скидку, депозит и создает платеж.")
            .Produces<RentalResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPost("/{rentalId:guid}/return", async (Guid rentalId, ReturnRentalRequest request, IRentalService rentals, IMapper mapper) =>
            {
                try
                {
                    var rental = await rentals.ReturnAsync(rentalId, request);
                    return rental is null
                        ? Results.NotFound(new ErrorResponse { Message = "Аренда не найдена." })
                        : Results.Ok(mapper.Map(rental));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Вернуть оборудование")
            .WithDescription("Возвращает остатки на склад, считает просрочку, штраф и обновляет платеж.")
            .Produces<RentalResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapGet("/{rentalId:guid}/act", async (Guid rentalId, IRentalService rentals, IActService acts) =>
            {
                var rental = await rentals.GetByIdAsync(rentalId);
                if (rental is null)
                {
                    return Results.NotFound(new ErrorResponse { Message = "Аренда не найдена." });
                }

                var act = acts.BuildRentalAct(rental);
                return Results.File(act.Content, act.ContentType, act.FileName);
            })
            .WithSummary("Скачать акт аренды")
            .WithDescription("Формирует текстовый файл с оборудованием, суммами, депозитом, штрафами и статусом платежа.")
            .Produces(StatusCodes.Status200OK, contentType: "text/plain")
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{rentalId:guid}", async (Guid rentalId, IRentalService rentals) =>
            {
                var deleted = await rentals.DeleteAsync(rentalId);
                return deleted
                    ? Results.NoContent()
                    : Results.NotFound(new ErrorResponse { Message = "Аренда не найдена." });
            })
            .WithSummary("Удалить аренду")
            .WithDescription("Если аренда активна, перед удалением возвращает оборудование на склад.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
