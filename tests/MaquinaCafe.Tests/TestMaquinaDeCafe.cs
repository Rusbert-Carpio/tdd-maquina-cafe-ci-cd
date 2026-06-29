using MaquinaCafe.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MaquinaCafe.Tests;

[TestClass]
public class TestMaquinaDeCafe
{
    private Cafetera _cafetera = null!;
    private Vaso _vasosPequeno = null!;
    private Vaso _vasosMediano = null!;
    private Vaso _vasosGrande = null!;
    private Azucarero _azucarero = null!;
    private MaquinaDeCafe _maquinaDeCafe = null!;

    [TestInitialize]
    public void Setup()
    {
        _cafetera = new Cafetera(50);
        _vasosPequeno = new Vaso(5, 10);
        _vasosMediano = new Vaso(5, 20);
        _vasosGrande = new Vaso(5, 30);
        _azucarero = new Azucarero(20);

        _maquinaDeCafe = new MaquinaDeCafe();
        _maquinaDeCafe.SetCafetera(_cafetera);
        _maquinaDeCafe.SetVasosPequeno(_vasosPequeno);
        _maquinaDeCafe.SetVasosMediano(_vasosMediano);
        _maquinaDeCafe.SetVasosGrande(_vasosGrande);
        _maquinaDeCafe.SetAzucarero(_azucarero);
    }

    [TestMethod]
    public void DeberiaDevolverUnVasoPequeno()
    {
        Vaso? vaso = _maquinaDeCafe.GetTipoDeVaso("pequeno");

        Assert.AreEqual(_maquinaDeCafe.GetVasosPequeno(), vaso);
    }

    [TestMethod]
    public void DeberiaDevolverUnVasoMediano()
    {
        Vaso? vaso = _maquinaDeCafe.GetTipoDeVaso("mediano");

        Assert.AreEqual(_maquinaDeCafe.GetVasosMediano(), vaso);
    }

    [TestMethod]
    public void DeberiaDevolverUnVasoGrande()
    {
        Vaso? vaso = _maquinaDeCafe.GetTipoDeVaso("grande");

        Assert.AreEqual(_maquinaDeCafe.GetVasosGrande(), vaso);
    }

    [TestMethod]
    public void DeberiaDevolverNoHayVasos()
    {
        Vaso? vaso = _maquinaDeCafe.GetTipoDeVaso("pequeno");

        string resultado = _maquinaDeCafe.GetVasoDeCafe(vaso, 10, 2);

        Assert.AreEqual("No hay Vasos", resultado);
    }

    [TestMethod]
    public void DeberiaDevolverNoHayCafe()
    {
        _cafetera = new Cafetera(5);
        _maquinaDeCafe.SetCafetera(_cafetera);
        Vaso? vaso = _maquinaDeCafe.GetTipoDeVaso("pequeno");

        string resultado = _maquinaDeCafe.GetVasoDeCafe(vaso, 1, 2);

        Assert.AreEqual("No hay Cafe", resultado);
    }

    [TestMethod]
    public void DeberiaDevolverNoHayAzucar()
    {
        _azucarero = new Azucarero(2);
        _maquinaDeCafe.SetAzucarero(_azucarero);
        Vaso? vaso = _maquinaDeCafe.GetTipoDeVaso("pequeno");

        string resultado = _maquinaDeCafe.GetVasoDeCafe(vaso, 1, 3);

        Assert.AreEqual("No hay Azucar", resultado);
    }

    [TestMethod]
    public void DeberiaRestarCafe()
    {
        Vaso? vaso = _maquinaDeCafe.GetTipoDeVaso("pequeno");

        _maquinaDeCafe.GetVasoDeCafe(vaso, 1, 3);

        int resultado = _maquinaDeCafe.GetCafetera().GetCantidadCafe();

        Assert.AreEqual(40, resultado);
    }

    [TestMethod]
    public void DeberiaRestarVaso()
    {
        Vaso? vaso = _maquinaDeCafe.GetTipoDeVaso("pequeno");

        _maquinaDeCafe.GetVasoDeCafe(vaso, 1, 3);

        int resultado = _maquinaDeCafe.GetVasosPequeno().GetCantidadVasos();

        Assert.AreEqual(4, resultado);
    }

    [TestMethod]
    public void DeberiaRestarAzucar()
    {
        Vaso? vaso = _maquinaDeCafe.GetTipoDeVaso("pequeno");

        _maquinaDeCafe.GetVasoDeCafe(vaso, 1, 3);

        int resultado = _maquinaDeCafe.GetAzucarero().GetCantidadAzucar();

        Assert.AreEqual(17, resultado);
    }

    [TestMethod]
    public void DeberiaDevolverFelicitaciones()
    {
        Vaso? vaso = _maquinaDeCafe.GetTipoDeVaso("pequeno");

        string resultado = _maquinaDeCafe.GetVasoDeCafe(vaso, 1, 3);

        Assert.AreEqual("Felicitaciones", resultado);
    }
}
