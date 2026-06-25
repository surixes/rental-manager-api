using rental_manager.dto;
using rental_manager.dto.request;
using rental_manager.dto.response;
using rental_manager.interfaces;

namespace rental_manager.api;

public static class EquipmentEndpoints
{
    public static RouteGroupBuilder MapEquipmentEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/equipment").WithTags("Equipment");

        group.MapGet("/", async (IEquipmentService equipment, IMapper mapper) =>
            {
                var result = await equipment.GetAllAsync();
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить список оборудования")
            .Produces<IEnumerable<EquipmentResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{equipmentId:guid}", async (Guid equipmentId, IEquipmentService equipment, IMapper mapper) =>
            {
                var item = await equipment.GetByIdAsync(equipmentId);
                return item is null
                    ? Results.NotFound(new ErrorResponse { Message = "Оборудование не найдено." })
                    : Results.Ok(mapper.Map(item));
            })
            .WithSummary("Получить оборудование по идентификатору")
            .Produces<EquipmentResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateEquipmentRequest request, IEquipmentService equipment, IMapper mapper) =>
            {
                try
                {
                    var item = await equipment.CreateAsync(request);
                    return Results.Created($"/api/equipment/{item.Id}", mapper.Map(item));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Добавить оборудование")
            .Produces<EquipmentResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{equipmentId:guid}", async (Guid equipmentId, UpdateEquipmentRequest request, IEquipmentService equipment, IMapper mapper) =>
            {
                try
                {
                    var item = await equipment.UpdateAsync(equipmentId, request);
                    return item is null
                        ? Results.NotFound(new ErrorResponse { Message = "Оборудование не найдено." })
                        : Results.Ok(mapper.Map(item));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Изменить оборудование")
            .Produces<EquipmentResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/{equipmentId:guid}/remove-quantity", async (Guid equipmentId, ChangeEquipmentQuantityRequest request, IEquipmentService equipment, IMapper mapper) =>
            {
                var current = await equipment.GetByIdAsync(equipmentId);
                if (current is null)
                {
                    return Results.NotFound(new ErrorResponse { Message = "Оборудование не найдено." });
                }

                try
                {
                    var item = await equipment.RemoveQuantityAsync(equipmentId, request.Quantity);
                    return item is null
                        ? Results.NoContent()
                        : Results.Ok(mapper.Map(item));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Удалить часть экземпляров оборудования")
            .Produces<EquipmentResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{equipmentId:guid}", async (Guid equipmentId, IEquipmentService equipment) =>
            {
                try
                {
                    var deleted = await equipment.DeleteAsync(equipmentId);
                    return deleted
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse { Message = "Оборудование не найдено." });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Удалить оборудование")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/{equipmentId:guid}/maintenance", async (Guid equipmentId, CreateMaintenanceRequest request, IMaintenanceService maintenance, IMapper mapper) =>
            {
                try
                {
                    var record = await maintenance.StartAsync(equipmentId, request);
                    return Results.Created($"/api/equipment/{equipmentId}/maintenance-history", mapper.Map(record));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Отправить оборудование на обслуживание")
            .WithDescription("Уменьшает доступное количество и создает запись обслуживания на указанное число экземпляров.")
            .Produces<MaintenanceResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPost("/{equipmentId:guid}/finish-maintenance", async (Guid equipmentId, FinishMaintenanceRequest request, IMaintenanceService maintenance, IMapper mapper) =>
            {
                try
                {
                    var record = await maintenance.FinishAsync(equipmentId, request);
                    return record is null
                        ? Results.NotFound(new ErrorResponse { Message = "Оборудование не найдено." })
                        : Results.Ok(mapper.Map(record));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Завершить обслуживание оборудования")
            .Produces<MaintenanceResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapGet("/{equipmentId:guid}/maintenance-history", async (Guid equipmentId, IEquipmentService equipment, IMaintenanceService maintenance, IMapper mapper) =>
            {
                var item = await equipment.GetByIdAsync(equipmentId);
                if (item is null)
                {
                    return Results.NotFound(new ErrorResponse { Message = "Оборудование не найдено." });
                }

                var history = await maintenance.GetByEquipmentAsync(equipmentId);
                return Results.Ok(history.Select(mapper.Map));
            })
            .WithSummary("Получить историю обслуживания оборудования")
            .Produces<IEnumerable<MaintenanceResponse>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
