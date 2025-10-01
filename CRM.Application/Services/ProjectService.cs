using AutoMapper;
using CRM.Application.Dtos.Project;
using CRM.Application.Interfaces.Project;
using CRM.Domain.Interfaces;
using CRM.Domain.Models;

namespace CRM.Application.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IRepository<Project> _projectRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IMapper _mapper;

        public ProjectService(IRepository<Project> projectRepository, IRepository<Product> productRepository, IMapper mapper)
        {
            _projectRepository = projectRepository;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllAsync();

            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<ProjectDto>> GetAllProjectsAsync()
        {
            var projects = await _projectRepository.GetAllAsync();

            return _mapper.Map<IEnumerable<ProjectDto>>(projects);
        }

        public async Task<IEnumerable<ProductDto>> GetProductsByProjectIdAsync(int projectId)
        {
            var products = await _productRepository.FindAsync(p => p.ProjectId == projectId);

            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }
    }
}
