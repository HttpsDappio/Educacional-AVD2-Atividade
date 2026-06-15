using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Academico.Models
{
    public class Instituicao
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome da instituição é obrigatório.")]
        [DisplayName("Nome da Instituição")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O endereço é obrigatório.")]
        [DisplayName("Endereço")]
        public string Endereco { get; set; } = string.Empty;

        public virtual ICollection<Departamento> Departamentos { get; set; } = new List<Departamento>();
    }
}