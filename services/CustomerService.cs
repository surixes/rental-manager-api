using Microsoft.EntityFrameworkCore;
using rental_manager.database;
using rental_manager.dto.request;
using rental_manager.interfaces;
using rental_manager.model;

namespace rental_manager.services;

/// <summary>
/// CRUD арендаторов
/// </summary>
public class CustomerService(RentalDbContext db) : ICustomerService
{
    public async Task<IReadOnlyList<Customer>> GetAllAsync()
        => await db.Customers
            .AsNoTracking()
            .OrderBy(x => x.FullName)
            .ToListAsync();

    public async Task<Customer?> GetByIdAsync(Guid id)
        => await db.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Customer> CreateAsync(CreateCustomerRequest request)
    {
        Validate(request.FullName, request.Email, request.ReliabilityScore);

        var customer = new Customer
        {
            Id = request.Id ?? Guid.NewGuid(),
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Phone = request.Phone.Trim(),
            ReliabilityScore = request.ReliabilityScore,
            ActiveRentalsCount = 0,
            TotalPenaltyAmount = 0
        };

        if (await db.Customers.AnyAsync(x => x.Id == customer.Id))
        {
            throw new InvalidOperationException("Арендатор с таким id уже существует.");
        }

        if (await db.Customers.AnyAsync(x => x.Email == customer.Email))
        {
            throw new InvalidOperationException("Арендатор с таким email уже существует.");
        }

        db.Customers.Add(customer);
        await db.SaveChangesAsync();
        return customer;
    }

    public async Task<Customer?> UpdateAsync(Guid id, UpdateCustomerRequest request)
    {
        Validate(request.FullName, request.Email, request.ReliabilityScore);

        var customer = await db.Customers.FirstOrDefaultAsync(x => x.Id == id);
        if (customer is null)
        {
            return null;
        }

        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Customers.AnyAsync(x => x.Id != id && x.Email == email))
        {
            throw new InvalidOperationException("Другой арендатор уже использует такой email.");
        }

        customer.FullName = request.FullName.Trim();
        customer.Email = email;
        customer.Phone = request.Phone.Trim();
        customer.ReliabilityScore = request.ReliabilityScore;

        await db.SaveChangesAsync();
        return customer;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var customer = await db.Customers.FirstOrDefaultAsync(x => x.Id == id);
        if (customer is null)
        {
            return false;
        }

        var hasActiveRentals = await db.RentalOrders.AnyAsync(x =>
            x.CustomerId == id && x.Status == RentalStatus.Active);

        if (hasActiveRentals)
        {
            throw new InvalidOperationException("Нельзя удалить арендатора: у него есть активная аренда.");
        }

        db.Customers.Remove(customer);
        await db.SaveChangesAsync();
        return true;
    }

    private static void Validate(string fullName, string email, int reliabilityScore)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("ФИО арендатора не должно быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            throw new ArgumentException("Email арендатора некорректен.");
        }

        if (reliabilityScore is < 0 or > 100)
        {
            throw new ArgumentException("Рейтинг надежности должен быть от 0 до 100.");
        }
    }
}
