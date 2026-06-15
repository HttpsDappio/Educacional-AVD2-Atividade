using Academico.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Academico.Repositories
{
    public class InMemoryProfessorRepository : IProfessorRepository
    {
        private static readonly List<Professor> _professores = new List<Professor>();

        public Task<IEnumerable<Professor>> GetAll()
        {
            return Task.FromResult<IEnumerable<Professor>>(_professores.OrderBy(p => p.Nome));
        }

        public Task<Professor?> GetById(int id)
        {
            var professor = _professores.FirstOrDefault(p => p.ProfessorID == id);
            return Task.FromResult(professor);
        }

        public Task Create(Professor professor)
        {
            professor.ProfessorID = _professores.Count > 0 ? _professores.Max(p => p.ProfessorID) + 1 : 1;
            _professores.Add(professor);
            return Task.CompletedTask;
        }

        public Task Edit(Professor professor)
        {
            var index = _professores.FindIndex(p => p.ProfessorID == professor.ProfessorID);
            if (index != -1)
            {
                _professores[index] = professor;
            }
            return Task.CompletedTask;
        }

        public Task Delete(int id)
        {
            var professor = _professores.FirstOrDefault(p => p.ProfessorID == id);
            if (professor != null)
            {
                _professores.Remove(professor);
            }
            return Task.CompletedTask;
        }
    }
}