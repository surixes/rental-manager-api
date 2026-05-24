using Microsoft.EntityFrameworkCore;
using rental_manager.database;
using rental_manager.dto.request;
using rental_manager.interfaces;
using rental_manager.model;

namespace rental_manager.services;

/// <summary>
/// Сервис платежей по арендам
/// </summary>
public class PaymentService(RentalDbContext db) : IPaymentService
{
    public async Task<IReadOnlyList<Payment>> GetAllAsync()
        => await db.Payments
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync();

    public async Task<Payment?> GetByIdAsync(Guid id)
        => await db.Payments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Payment?> PayAsync(Guid id, PayPaymentRequest request)
    {
        if (request.Amount <= 0)
        {
            throw new ArgumentException("Сумма платежа должна быть больше нуля.");
        }

        var payment = await db.Payments.FirstOrDefaultAsync(x => x.Id == id);
        if (payment is null)
        {
            return null;
        }

        if (payment.Status is PaymentStatus.Cancelled or PaymentStatus.Paid)
        {
            throw new InvalidOperationException("Этот платеж уже закрыт.");
        }

        payment.PaidAmount += request.Amount;
        payment.Method = request.Method.Trim();

        if (payment.PaidAmount >= payment.TotalAmount)
        {
            payment.PaidAmount = payment.TotalAmount;
            payment.Status = PaymentStatus.Paid;
            payment.PaidAtUtc = DateTime.UtcNow;
        }
        else
        {
            payment.Status = PaymentStatus.PartiallyPaid;
        }

        await db.SaveChangesAsync();
        return payment;
    }
}
