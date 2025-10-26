using MinimalApi.Dominio.Entidades;
namespace Test.Domain.Entidades
{
    [TestClass]
    public class VeiculosTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            // Arrange

            Veiculo veiculo = new()
            {
                // Act
                Ano = 2013,
                Id = 1,
                Marca = "Hyundai Motor",
                Nome = "HB20"
            };

            // Assert
            Assert.AreEqual(1, veiculo.Id);
            Assert.AreEqual("Hyundai Motor", veiculo.Marca);
            Assert.AreEqual("HB20", veiculo.Nome);
            Assert.AreEqual(2013, veiculo.Ano);
        }
    }
}
