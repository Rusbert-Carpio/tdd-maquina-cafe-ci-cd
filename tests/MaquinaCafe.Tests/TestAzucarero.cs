using MaquinaCafe.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MaquinaCafe.Tests;

[TestClass]
public class TestAzucarero
{
    private Azucarero _azucarero = null!;

    [TestInitialize]
    public void Setup()
    {
        _azucarero = new Azucarero(10);
    }

    [TestMethod]
    public void DeberiaDevolverVerdaderoSiHaySuficienteAzucarEnElAzucarero()
    {
        bool resultado = _azucarero.HasAzucar(5);

        Assert.AreEqual(true, resultado);

        resultado = _azucarero.HasAzucar(10);

        Assert.AreEqual(true, resultado);
    }

    [TestMethod]
    public void DeberiaDevolverFalsoPorqueNoHaySuficienteAzucarEnElAzucarero()
    {
        bool resultado = _azucarero.HasAzucar(15);

        Assert.AreEqual(false, resultado);
    }

    [TestMethod]
    public void DeberiaRestarAzucarAlAzucarero()
    {
        _azucarero.GiveAzucar(5);

        Assert.AreEqual(5, _azucarero.GetCantidadAzucar());

        _azucarero.GiveAzucar(2);

        Assert.AreEqual(3, _azucarero.GetCantidadAzucar());
    }
}
