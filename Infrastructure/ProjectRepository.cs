using Core.Interfaces;
using Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
  public class ProjectRepository : IProjectRepository
  {
    private readonly AppDbContext _context;
    
    public ProjectRepository(AppDbContext context) => _context = context;

    public async Task<Project> CreateAsync(Project project)
    {
      _context.Projects.Add(project);
      await _context.SaveChangesAsync();
      return project;
    }

    public async Task DeleteAsync(Guid id)
    {
      var project = await _context.Projects.FindAsync(id);

      if (project is null) {
        throw new KeyNotFoundException("Project not found");
      }

      _context.Projects.Remove(project);
      await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Project>> GetAllAsync()
    {
      return await _context.Projects.ToListAsync();
    }

    public async Task<Project?> GetByIdAsync(Guid id)
    {
      return await _context.Projects.FindAsync(id)
            ?? throw new KeyNotFoundException("Project not found");
    }

    public async Task UpdateAsync(Project project)
    {
      _context.Projects.Update(project);
      await _context.SaveChangesAsync();
    }
  }
}
