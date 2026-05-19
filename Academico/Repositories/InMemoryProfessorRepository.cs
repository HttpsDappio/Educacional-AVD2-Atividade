using Academico.Models;

namespace Academico.Repositories
{
    public class InMemoryProfessorRepository : IProfessorRepository
    {
        private readonly List<Professor> _professores = new List<Professor>();
        private int _nextId = 1;

        public async Task<IEnumerable<Professor>> GetAll()
        {
            return await Task.FromResult(_professores);
        }

        public async Task<Professor> GetById(int id)
        {
            var professor = _professores.FirstOrDefault(p => p.ProfessorID == id);
            return await Task.FromResult(professor);
        }

        public async Task Create(Professor professor)
        {
            professor.ProfessorID = _nextId++;
            _professores.Add(professor);
            await Task.CompletedTask;
        }

        public async Task Edit(Professor professor)
        {
            var existing = _professores.FirstOrDefault(p => p.ProfessorID == professor.ProfessorID);
            if (existing != null)
            {
                existing.Nome = professor.Nome;
                existing.DataNascimento = professor.DataNascimento;
                existing.Titulacao = professor.Titulacao;
                existing.Telefone = professor.Telefone;
                existing.Cep = professor.Cep;
                existing.Endereco = professor.Endereco;
                existing.Complemento = professor.Complemento;
                existing.Bairro = professor.Bairro;
                existing.Municipio = professor.Municipio;
                existing.Uf = professor.Uf;
            }
            await Task.CompletedTask;
        }

        public async Task Delete(int id)
        {
            var professor = _professores.FirstOrDefault(p => p.ProfessorID == id);
            if (professor != null)
            {
                _professores.Remove(professor);
            }
            await Task.CompletedTask;
        }
    }
}