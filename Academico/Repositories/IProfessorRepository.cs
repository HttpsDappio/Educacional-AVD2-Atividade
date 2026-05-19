using Academico.Models;

namespace Academico.Repositories
{
    public interface IProfessorRepository
    {
        Task<IEnumerable<Professor>> GetAll();
        Task<Professor> GetById(int id);
        Task Create(Professor professor);
        Task Edit(Professor professor);
        Task Delete(int id);
    }
}