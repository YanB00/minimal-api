using MinimalApi.Dominio.Entidades;
using MinimalApi.Dominio.Interfaces;

namespace Test.Mocks
{
    public class VeiculoServicoMock : iVeiculoServico
    {
        private static readonly List<Veiculo> veiculos = new(){
            new Veiculo{
                Id = 1,
                Ano = 2013,
                Marca = "Hyundai Motor",
                Nome = "HB20"
            },            
            new Veiculo{
                Id = 2,
                Ano = 2025,
                Marca = "BYD",
                Nome = "BYD Dolphin"
            }
        };

        

        public void Apagar(Veiculo veiculo)
        {
            veiculos.Remove(veiculo);
        }

        public void Atualizar(Veiculo veiculo)
        {
            veiculos[veiculo.Id] = veiculo;
            
        }

        public Veiculo? BuscaPorId(int id)
        {
            return veiculos.Find(veiculo => veiculo.Id == id);
        }

        public void Incluir(Veiculo veiculo)
        {
            veiculo.Id = veiculos.Count + 1;
            veiculos.Add(veiculo);

        }

        public List<Veiculo> Todos(int? pagina = 1, string? nome = null, string? marca = null)
        {
            return veiculos;
        }
    }
}