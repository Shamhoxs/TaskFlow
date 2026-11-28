using Core.DTOs.Projects;
using Core.Entities;
using Core.Interfaces.Services;
using Core.Interfaces.UnitOfWork;

namespace Core.Services;

public class ProjectService : IProjectService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProjectService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ProjectResponseDto>> GetAllAsync()
    {
        var projects = await _unitOfWork.Projects.GetAllAsync();

        return projects.Select(p => new ProjectResponseDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            CreatedAt = p.CreatedAt
        });
    }

    public async Task<ProjectResponseDto?> GetByIdAsync(int id)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(id);

        if (project == null)
            return null;

        return new ProjectResponseDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreatedAt
        };
    }

    public async Task<ProjectResponseDto> CreateAsync(CreateProjectDto dto)
    {
        var project = new Project
        {
            Name = dto.Name,
            Description = dto.Description
        };

        await _unitOfWork.Projects.AddAsync(project);

        await _unitOfWork.SaveChangesAsync();

        return new ProjectResponseDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreatedAt
        };
    }

    public async Task<bool> UpdateAsync(int id, UpdateProjectDto dto)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(id);

        if (project == null)
            return false;

        project.Name = dto.Name;
        project.Description = dto.Description;

        _unitOfWork.Projects.Update(project);

        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(id);

        if (project == null)
            return false;

        _unitOfWork.Projects.Delete(project);

        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}