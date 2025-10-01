using CRM.Application.Dtos.Customer;
using CRM.Application.Dtos.Lead;
using CRM.Shared.Results;

namespace CRM.Application.Interfaces.Customers
{
    public interface ICustomerService
    {
        Task<PagedResult<CustomerDto>> GetAllCustomersAsync(GetCustomerRequest request);
        Task<List<SalutationOption>> GetAllSalutationsAsync();
        Task AddContactAsync(int customerId, AddContactRequest newContact);
        Task AddContactRangeAsync(int customerId, List<AddContactRequest> newContacts);
    }
}
