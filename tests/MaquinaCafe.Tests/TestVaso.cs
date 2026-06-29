using MaquinaCafe.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MaquinaCafe.Tests;

[TestClass]
public class TestVaso
{
    [TestMethod]
    public void DeberiaDevolverVerdaderoSiExistenVasos()
    {
        Vaso vasosPequenos = new(2, 10);

        bool resultado = vasosPequenos.HasVasos(1);

        Assert.AreEqual(true, resultado);
    }

    [TestMethod]
    public void DeberiaDevolverFalsoSiNoExistenVasos()
    {
        Vaso vasosPequenos = new(1, 10);

        bool resultado = vasosPequenos.HasVasos(2);

        Assert.AreEqual(false, resultado);
    }

    [TestMethod]
    public void DeberiaRestarCantidadDeVasos()
    {
        Vaso vasosPequenos = new(5, 10);

        vasosPequenos.GiveVasos(1);

        Assert.AreEqual(4, vasosPequenos.GetCantidadVasos());
    }
}
