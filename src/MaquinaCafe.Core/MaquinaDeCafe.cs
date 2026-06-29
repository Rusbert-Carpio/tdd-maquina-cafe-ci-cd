namespace MaquinaCafe.Core;

public class MaquinaDeCafe
{
    public const string MensajeNoHayVasos = "No hay Vasos";
    public const string MensajeNoHayCafe = "No hay Cafe";
    public const string MensajeNoHayAzucar = "No hay Azucar";
    public const string MensajeFelicitaciones = "Felicitaciones";

    private Cafetera _cafetera = new(0);
    private Vaso _vasosPequeno = new(0, 3);
    private Vaso _vasosMediano = new(0, 5);
    private Vaso _vasosGrande = new(0, 7);
    private Azucarero _azucarero = new(0);

    public Cafetera GetCafetera()
    {
        return _cafetera;
    }

    public void SetCafetera(Cafetera cafetera)
    {
        _cafetera = cafetera ?? throw new ArgumentNullException(nameof(cafetera));
    }

    public Vaso GetVasosPequeno()
    {
        return _vasosPequeno;
    }

    public void SetVasosPequeno(Vaso vasosPequeno)
    {
        _vasosPequeno = vasosPequeno ?? throw new ArgumentNullException(nameof(vasosPequeno));
    }

    public Vaso GetVasosMediano()
    {
        return _vasosMediano;
    }

    public void SetVasosMediano(Vaso vasosMediano)
    {
        _vasosMediano = vasosMediano ?? throw new ArgumentNullException(nameof(vasosMediano));
    }

    public Vaso GetVasosGrande()
    {
        return _vasosGrande;
    }

    public void SetVasosGrande(Vaso vasosGrande)
    {
        _vasosGrande = vasosGrande ?? throw new ArgumentNullException(nameof(vasosGrande));
    }

    public Azucarero GetAzucarero()
    {
        return _azucarero;
    }

    public void SetAzucarero(Azucarero azucarero)
    {
        _azucarero = azucarero ?? throw new ArgumentNullException(nameof(azucarero));
    }

    public Vaso? GetTipoDeVaso(string tipoDeVaso)
    {
        string tipoNormalizado = tipoDeVaso.Trim().ToLowerInvariant();

        return tipoNormalizado switch
        {
            "pequeno" or "pequeño" => _vasosPequeno,
            "mediano" => _vasosMediano,
            "grande" => _vasosGrande,
            _ => null
        };
    }

    public string GetVasoDeCafe(Vaso? vaso, int cantidadDeVasos, int cantidadDeAzucar)
    {
        if (vaso is null || !vaso.HasVasos(cantidadDeVasos))
        {
            return MensajeNoHayVasos;
        }

        int cantidadCafeNecesaria = vaso.GetContenido() * cantidadDeVasos;

        if (!_cafetera.HasCafe(cantidadCafeNecesaria))
        {
            return MensajeNoHayCafe;
        }

        if (!_azucarero.HasAzucar(cantidadDeAzucar))
        {
            return MensajeNoHayAzucar;
        }

        vaso.GiveVasos(cantidadDeVasos);
        _cafetera.GiveCafe(cantidadCafeNecesaria);
        _azucarero.GiveAzucar(cantidadDeAzucar);

        return MensajeFelicitaciones;
    }
}
