using System.Text.Json.Serialization;

namespace WEBAPI.Models
{
    public class MarcaModel
    {
        public int idMarca { get; set; }
        public string Creator { get; set; }
        public string Nome { get; set; }
        [JsonIgnore]
        public ICollection<CarroModel> Carro {get; set; }
    }
}
