using AutoMapper;
using CRM.Application.Dtos.Customer;
using CRM.Application.Dtos.Lead;
using CRM.Application.Interfaces.Customers;
using CRM.Domain.Filters;
using CRM.Domain.Interfaces;
using CRM.Domain.Models;
using CRM.Shared.Results;

namespace CRM.Application.Services
{
    public sealed class CustomerService : ICustomerService
    {
        private readonly IMapper _mapper;
        private readonly ICustomerRepository _customerRepository;
        private readonly IRepository<ContactSalutation> _salutationRepository;
        private readonly IRepository<Contact> _contactRepository;
        private readonly IRepository<CustomerContact> _customerContactRepository;
        private readonly IUnitOfWork _unitOfWork;
        public CustomerService(
            ICustomerRepository customerRepository,
            IRepository<ContactSalutation> salutationRepository,
            IRepository<Contact> contactRepository,
            IRepository<CustomerContact> customerContactRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork)
        {
            _customerRepository = customerRepository;
            _salutationRepository = salutationRepository;
            _contactRepository = contactRepository;
            _customerContactRepository = customerContactRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task AddContactAsync(int customerId, AddContactRequest newContact)
        {
            var contact = new Contact
            {
                ContactName = newContact.ContactName,
                ContactPhone = newContact.ContactPhone,
                ContactEmail = newContact.ContactEmail,
                ContactAddress = newContact.ContactAddress,
                ContactSalutationId = newContact.ContactSalutationId,
                ContactDescription = newContact.ContactDescription,
                CreateDate = DateTime.UtcNow,
            };


            var customerContact = new CustomerContact
            {
                CustomerId = customerId,
                Contact = contact,
                Role = newContact.ContactRole
            };

            contact.CustomerContacts = new List<CustomerContact> { customerContact };

            await _contactRepository.AddAsync(contact);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task AddContactRangeAsync(int customerId, List<AddContactRequest> newContacts)
        {
            var contacts = newContacts.Select(newContact => new Contact
            {
                ContactName = newContact.ContactName,
                ContactPhone = newContact.ContactPhone,
                ContactEmail = newContact.ContactEmail,
                ContactAddress = newContact.ContactAddress,
                ContactSalutationId = newContact.ContactSalutationId,
                ContactDescription = newContact.ContactDescription,
                CreateDate = DateTime.UtcNow,
                CustomerContacts = new List<CustomerContact>
                {
                    new CustomerContact
                    {
                        CustomerId = customerId,
                        Role = newContact.ContactRole
                    }
                }
            }).ToList();

            await _contactRepository.AddRangeAsync(contacts);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<PagedResult<CustomerDto>> GetAllCustomersAsync(GetCustomerRequest request)
        {
            var filter = new CustomerFilter
            {
                Keyword = request.Keyword,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };

            var customers = await _customerRepository.GetAllCustomersAsync(filter);

            var customerDtos = _mapper.Map<IEnumerable<CustomerDto>>(customers.Items);

            return new PagedResult<CustomerDto>(customerDtos, customers.TotalCount, customers.PageSize, customers.PageNumber);
        }

        public async Task<List<SalutationOption>> GetAllSalutationsAsync()
        {
            var salutations = await _salutationRepository.GetAllAsync();
            return salutations
                .Select(s => new SalutationOption
                {
                    Id = s.ContactSalutationId,
                    Name = s.ContactSalutationName
                })
                .ToList();
        }
    }
}
