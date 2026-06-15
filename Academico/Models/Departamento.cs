using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.Models
{
    public class Departamento
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do departamento é obrigatório.")]
        [DisplayName("Nome do Departamento")]
        public string Nome { get; set; } = string.Empty;

        // Chave Estrangeira para Instituição
        [DisplayName("Instituição")]
        public int InstituicaoId { get; set; }

        [DisplayName("Instituição")]
        public virtual Instituicao? Instituicao { get; set; }

        public virtual ICollection<Curso> Cursos { get; set; } = new List<Curso>();
    }
}