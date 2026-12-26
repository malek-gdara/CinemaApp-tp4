using AspCoreFirstApp.Models;
using AspCoreFirstApp.Models.ViewModels;
using AspCoreFirstApp.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Services;

public interface ICustomerService
{
    Task<List<Customer>> GetAllAsync();
    Task<List<CustomerListItemVM>> GetListAsync();
    Task<List<MembershipType>> GetMembershipTypesAsync();
    Task CreateAsync(Customer customer);
}

public class CustomerService : ICustomerService
{
    private readonly IGenericRepository<Customer> _customers;
    private readonly IGenericRepository<MembershipType> _memberships;

    public CustomerService(IGenericRepository<Customer> customers, IGenericRepository<MembershipType> memberships)
    {
        _customers = customers;
        _memberships = memberships;
    }

    public Task<List<Customer>> GetAllAsync() => _customers.Query().AsNoTracking().ToListAsync();

    public Task<List<CustomerListItemVM>> GetListAsync()
        => _customers.Query().AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CustomerListItemVM
            {
                Name = c.Name,
                Email = c.Email,
                MembershipName = c.MembershipType!.Name,
                DiscountPercent = c.MembershipType.DiscountPercent
            })
            .ToListAsync();

    public Task<List<MembershipType>> GetMembershipTypesAsync() => _memberships.Query().AsNoTracking().ToListAsync();

    public async Task CreateAsync(Customer customer)
    {
        await _customers.AddAsync(customer);
        await _customers.SaveChangesAsync();
    }
}
