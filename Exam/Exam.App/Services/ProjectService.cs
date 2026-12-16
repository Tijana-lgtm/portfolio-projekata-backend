using AutoMapper;
using Exam.App.Domain;
using Exam.App.Domain.Repositories;
using Exam.App.Services.Dtos;
using Exam.App.Services.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace Exam.App.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IMapper _mapper;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProjectService(IProjectRepository projectRepository, IMapper mapper, UserManager<ApplicationUser> userManager)
    {
        _projectRepository = projectRepository;
        _mapper = mapper;
        _userManager = userManager;
    }

    public async Task<ProjectDto> CreateAsync(ProjectDto dto, string username)
    {
        var user = await _userManager.FindByNameAsync(username);
        var project = new Project
        {
            Name = dto.Name,
            Description = dto.Description,
            StartedAt = dto.StartedAt,
            Status = ProjectStatus.Draft,
            UserId = user.Id
        };

        var created = await _projectRepository.CreateAsync(project);
        return _mapper.Map<ProjectDto>(created);
    }

    public async Task<ProjectDto> UpdateAsync(int id, ProjectDto dto, string username)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null)
            throw new NotFoundException(id);

        //Izmena za 6. tacku
        var user = await _userManager.FindByNameAsync(username);
        if (project.UserId != user.Id)
        {
            throw new ForbiddenException("Nemate pravo na ovaj projekat.");
        }

        project.Name = dto.Name;
        project.Description = dto.Description;

        //Izmena za 5. tacku
        project.StartedAt = dto.StartedAt;

        await _projectRepository.UpdateAsync(project);
        return _mapper.Map<ProjectDto>(project);
    }

    public async Task DeleteAsync(int id, string username)
    {
        //Izmena za 6. tacku
        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null)
            throw new NotFoundException(id);

        var user = await _userManager.FindByNameAsync(username);
        if (project.UserId != user.Id)
        {
            throw new ForbiddenException("Nemate pravo na ovaj projekat.");
        }

        await _projectRepository.DeleteAsync(id);
    }

    public async Task<List<ProjectDto>> GetByUserIdAsync(string userId)
    {
        var projects = await _projectRepository.GetByUserIdAsync(userId);
        return _mapper.Map<List<ProjectDto>>(projects);
    }

    public async Task<List<ProjectDto>> GetOwnedAsync(string username)
    {
        var user = await _userManager.FindByNameAsync(username);
        return await GetByUserIdAsync(user.Id);
    }

    //Izmena za 2. tacku
    public async Task<List<ProjectDto>> GetProjectsVisibleToOthersAsync(string userId)
    {
        var projects = await _projectRepository.GetProjectsVisibleToOthersAsync(userId);
        return _mapper.Map<List<ProjectDto>>(projects);
    }

    public async Task<ProjectDto> StartAsync(int id, string username)
    {
        var project = await _projectRepository.GetByIdAsync(id);

        if (project == null)
        {
            throw new NotFoundException(id);
        }

        var user = await _userManager.FindByNameAsync(username);
        if (project.UserId != user.Id)
        {
            throw new ForbiddenException("Nemate pravo na ovaj projekat.");
        }

        if (project.Status != ProjectStatus.Draft)
        {
            throw new BadRequestException("Samo projekat u pripremi moze da se zapocne.");
        }

        project.Status = ProjectStatus.Published;
        await _projectRepository.UpdateAsync(project);
        return _mapper.Map<ProjectDto>(project);
    }

    public async Task <ProjectDto> CompleteAsync (int id, string username)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null)
        {
            throw new NotFoundException(id);
        }

        var user = await _userManager.FindByNameAsync(username);
        if (project.UserId != user.Id)
        {
            throw new ForbiddenException("Nemate pravo na ovaj projekat.");
        }

        if (project.Status != ProjectStatus.Published)
        {
            throw new BadRequestException("Samo projekat u realizaciji moze da se zakljuci.");
        }

        project.Status = ProjectStatus.Completed;  
        project.CompletedAt = DateTime.UtcNow;

        await _projectRepository.UpdateAsync(project);
        return _mapper.Map <ProjectDto>(project);
    }

    public async Task <ProjectDto> ResetAsync (int id, string username)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null)
        {
            throw new NotFoundException(id);
        }

        var user = await _userManager.FindByNameAsync(username);
        if (project.UserId!=user.Id)
        {
            throw new ForbiddenException("Nemate pravo na ovaj projekat.");
        }

        if (project.Status!= ProjectStatus.Completed)
        {
            throw new BadRequestException ("Samo kompletiran projekat moze da se vrati u pripremu.");
        }

        project.Status = ProjectStatus.Draft;
        project.CompletedAt = null;

        await _projectRepository.UpdateAsync(project);
        return _mapper .Map<ProjectDto>(project);
    }
}
