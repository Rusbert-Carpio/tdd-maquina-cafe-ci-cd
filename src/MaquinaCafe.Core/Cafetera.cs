namespace MaquinaCafe.Core;

public class Cafetera
{
    public int CantidadCafe { get; private set; }

    public Cafetera(int cantidadCafe)
    {
        if (cantidadCafe < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidadCafe), "La cantidad de café no puede ser negativa.");
        }

        CantidadCafe = cantidadCafe;
    }

    public void SetCantidadCafe(int cantidadCafe)
    {
        if (cantidadCafe < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidadCafe), "La cantidad de café no puede ser negativa.");
        }

        CantidadCafe = cantidadCafe;
    }

    public int GetCantidadCafe()
    {
        return CantidadCafe;
    }

    public bool HasCafe(int cantidadCafe)
    {
        return cantidadCafe > 0 && CantidadCafe >= cantidadCafe;
    }

    public void GiveCafe(int cantidadCafe)
    {
        if (cantidadCafe <= 0)
        {
            return;
        }

        CantidadCafe -= cantidadCafe;
    }
}
