using System.Globalization;
using System.Text;
using rental_manager.interfaces;
using rental_manager.model;

namespace rental_manager.services;

/// <summary>
/// Формирует текстовый акт аренды
/// </summary>
public class ActService : IActService
{
    public ActFile BuildRentalAct(RentalOrder rental)
    {
        var culture = CultureInfo.GetCultureInfo("ru-RU");
        var sb = new StringBuilder();

        sb.AppendLine("RENTAL MANAGER");
        sb.AppendLine("Акт аренды оборудования");
        sb.AppendLine(new string('-', 48));
        sb.AppendLine($"Аренда: {rental.Id}");
        sb.AppendLine($"Статус: {rental.Status}");
        sb.AppendLine($"Клиент: {rental.CustomerName} ({rental.CustomerId})");
        sb.AppendLine($"Создано UTC: {rental.CreatedAtUtc:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine($"Период UTC: {rental.StartsAtUtc:yyyy-MM-dd HH:mm} .. {rental.DueAtUtc:yyyy-MM-dd HH:mm}");
        if (rental.ReturnedAtUtc is not null)
        {
            sb.AppendLine($"Фактический возврат UTC: {rental.ReturnedAtUtc:yyyy-MM-dd HH:mm}");
        }

        sb.AppendLine(new string('-', 48));
        sb.AppendLine("Оборудование:");
        foreach (var item in rental.Items)
        {
            sb.AppendLine($"- {item.EquipmentName} ({item.EquipmentId}) x {item.Quantity}");
            sb.AppendLine($"  ставка: {item.UnitDailyRate.ToString("N2", culture)} RUB/день, сумма: {item.LineRentalAmount.ToString("N2", culture)} RUB");
        }

        sb.AppendLine(new string('-', 48));
        sb.AppendLine($"Дней по плану: {rental.PlannedDays}");
        sb.AppendLine($"Аренда: {rental.RentalSubtotal.ToString("N2", culture)} RUB");
        sb.AppendLine($"Скидка: {rental.DiscountAmount.ToString("N2", culture)} RUB");
        sb.AppendLine($"Депозит: {rental.DepositTotal.ToString("N2", culture)} RUB");
        sb.AppendLine($"Плановая сумма: {rental.PlannedAmount.ToString("N2", culture)} RUB");

        if (rental.Status == RentalStatus.Returned)
        {
            sb.AppendLine($"Просрочка: {rental.OverdueDays} дн.");
            sb.AppendLine($"Штраф за просрочку и повреждения: {rental.PenaltyAmount.ToString("N2", culture)} RUB");
            sb.AppendLine($"ИТОГО после возврата: {rental.FinalAmount.ToString("N2", culture)} RUB");
        }
        else
        {
            sb.AppendLine($"ИТОГО к оплате: {rental.FinalAmount.ToString("N2", culture)} RUB");
        }

        if (rental.Payment is not null)
        {
            sb.AppendLine($"Платеж: {rental.Payment.Status}, оплачено {rental.Payment.PaidAmount.ToString("N2", culture)} RUB");
        }

        if (!string.IsNullOrWhiteSpace(rental.ReturnComment))
        {
            sb.AppendLine($"Комментарий возврата: {rental.ReturnComment}");
        }

        sb.AppendLine(new string('-', 48));
        sb.AppendLine("Спасибо за использование Rental Manager!");

        return new ActFile
        {
            Content = Encoding.UTF8.GetBytes(sb.ToString()),
            ContentType = "text/plain; charset=utf-8",
            FileName = $"rental-act-{rental.Id}.txt"
        };
    }
}
