using CRM.Application.Dtos.Project;

namespace CRM.Application.Interfaces.Project
{
    public interface IProjectService
    {
        Task<IEnumerable<ProjectDto>> GetAllProjectsAsync();
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<IEnumerable<ProductDto>> GetProductsByProjectIdAsync(int projectId);
    }
}
