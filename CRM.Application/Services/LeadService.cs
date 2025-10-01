using AutoMapper;
using CRM.Application.Dtos.Lead;
using CRM.Application.Interfaces.Leads;
using CRM.Domain.Filters;
using CRM.Domain.Interfaces;
using CRM.Domain.Models;
using CRM.Shared.Results;

namespace CRM.Application.Services
{
    public sealed class LeadService : ILeadService
    {
        private readonly ILeadRepository _leadRepository;
        private readonly IRepository<LeadPotentialLevel> _leadPotentialLevelRepository;
        private readonly IRepository<LeadStage> _leadStageRepository;
        private readonly IRepository<LeadSource> _leadSourceRepository;
        private readonly IRepository<Customer> _customerRepository;
        private readonly IUnitOfWork _unitOfWork;

        private readonly IMapper _mapper;

        public LeadService(
            ILeadRepository leadRepository,
            IRepository<LeadPotentialLevel> leadPotentialLevelRepository,
            IRepository<LeadStage> leadStageRepository,
            IRepository<LeadSource> leadSourceRepository,
            IRepository<Customer> customerRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _leadRepository = leadRepository;
            _leadPotentialLevelRepository = leadPotentialLevelRepository;
            _leadStageRepository = leadStageRepository;
            _leadSourceRepository = leadSourceRepository;
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<LeadDto>> AddLeadAsync(AddLeadRequest request)
        {
            try
            {
                var lead = new Lead
                {
                    LeadName = request.Name,
                    LeadAddress = request.Address,
                    LeadPhone = request.Phone,
                    LeadEmail = request.Email,
                    LeadSourceId = request.SourceId,
                    LeadPotentialLevelId = request.PotentialLevelId,
                    LeadStageId = 1,
                    EmployeeId = request.EmployeeId
                };

                var leadResult = await _leadRepository.AddAsync(lead);
                await _unitOfWork.SaveChangesAsync();

                var leadDto = _mapper.Map<LeadDto>(leadResult);

                if (leadResult != null)
                {
                    return Result.Success<LeadDto>(leadDto);
                }

                return Result.Failure<LeadDto>(new Error("ADD_LEAD_FAILED", $"Lỗi xảy ra khi thêm 1 lead"));
            }
            catch (Exception ex)
            {
                return Result.Failure<LeadDto>(new Error("ADD_LEAD_EXCEPTION", $"Lỗi xảy ra khi thêm 1 lead: {ex.Message}"));
            }
        }

        public async Task<IEnumerable<LeadPotentialLevelDto>> GetAllLeadPotentialLevelsAsync()
        {
            var leadPotentialLevels = await _leadPotentialLevelRepository.GetAllAsync();

            return leadPotentialLevels.Select(lpl => new LeadPotentialLevelDto
            {
                Id = lpl.LeadPotentialLevelId,
                Name = lpl.LeadPotentialLevelName
            });
        }

        public async Task<PagedResult<LeadDto>> GetAllLeadsAsync(GetLeadRequest request)
        {
            var filter = new LeadFilter
            {
                Keyword = request.Keyword,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };

            var leads = await _leadRepository.GetLeadsAsync(filter);

            var leadDtos = _mapper.Map<IEnumerable<LeadDto>>(leads.Items);

            return new PagedResult<LeadDto>(leadDtos, leads.TotalCount, leads.PageNumber, leads.PageSize);
        }

        public async Task<IEnumerable<LeadSourceDto>> GetAllLeadSourcesAsync()
        {
            var leadSources = await _leadSourceRepository.GetAllAsync();

            return leadSources.Select(ls => new LeadSourceDto
            {
                Id = ls.LeadSourceId,
                Name = ls.LeadSourceName
            });
        }

        public async Task<IEnumerable<LeadStageDto>> GetAllLeadStagesAsync()
        {
            var leadStages = await _leadStageRepository.GetAllAsync();

            return leadStages.Select(ls => new LeadStageDto
            {
                Id = ls.LeadStageId,
                Name = ls.LeadStageName
            });
        }

        public async Task<Result<LeadDto>> UpdateLeadAsync(UpdateLeadStageRequest request)
        {
            await _unitOfWork.BeginTransactionAsync();
            var lead = await _leadRepository.GetLeadByIdAsync(request.Id);

            if (lead == null)
            {
                return Result.Failure<LeadDto>(new Error("LEAD_NOT_FOUND", $"Không tìm thấy lead với Id: {request.Id}"));
            }

            lead.LeadStageId = request.StatusId;

            _leadRepository.Update(lead);

            if (request.StatusId == 3) // Chuyển sang "Đã chuyển đổi"
            {
                // tao 1 customer moi tu lead
                var customer = new Customer
                {
                    CustomerName = lead.LeadName,
                    CustomerAddress = lead.LeadAddress,
                    CustomerPhone = lead.LeadPhone,
                    CustomerEmail = lead.LeadEmail,
                    EmployeeId = lead.EmployeeId,
                    CreateDate = DateTime.Now,
                    CreateBy = lead.EmployeeId.ToString()
                };

                await _customerRepository.AddAsync(customer);
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            var leadDto = _mapper.Map<LeadDto>(lead);
            return Result.Success(leadDto);
        }
    }
}
