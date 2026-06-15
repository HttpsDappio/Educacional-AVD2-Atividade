using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.Models
{
    public class Curso
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do curso é obrigatório.")]
        [DisplayName("Nome do Curso")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A carga horária é obrigatória.")]
        [DisplayName("Carga Horária")]
        [Range(1, 10000, ErrorMessage = "A carga horária deve ser maior que zero.")]
        public int CargaHoraria { get; set; }

        // Chave Estrangeira para Departamento
        [DisplayName("Departamento")]
        public int DepartamentoId { get; set; }

        [DisplayName("Departamento")]
        public virtual Departamento? Departamento { get; set; }
    }
}