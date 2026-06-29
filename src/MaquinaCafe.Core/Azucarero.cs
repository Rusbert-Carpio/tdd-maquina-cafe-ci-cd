namespace MaquinaCafe.Core;

public class Azucarero
{
    public int CantidadAzucar { get; private set; }

    public Azucarero(int cantidadAzucar)
    {
        if (cantidadAzucar < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidadAzucar), "La cantidad de azúcar no puede ser negativa.");
        }

        CantidadAzucar = cantidadAzucar;
    }

    public void SetCantidadAzucar(int cantidadAzucar)
    {
        if (cantidadAzucar < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidadAzucar), "La cantidad de azúcar no puede ser negativa.");
        }

        CantidadAzucar = cantidadAzucar;
    }

    public int GetCantidadAzucar()
    {
        return CantidadAzucar;
    }

    public bool HasAzucar(int cantidadAzucar)
    {
        return cantidadAzucar >= 0 && CantidadAzucar >= cantidadAzucar;
    }

    public void GiveAzucar(int cantidadAzucar)
    {
        if (cantidadAzucar <= 0)
        {
            return;
        }

        CantidadAzucar -= cantidadAzucar;
    }
}
