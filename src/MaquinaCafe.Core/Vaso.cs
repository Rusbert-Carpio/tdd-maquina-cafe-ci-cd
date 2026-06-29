namespace MaquinaCafe.Core;

public class Vaso
{
    public int CantidadVasos { get; private set; }
    public int Contenido { get; private set; }

    public Vaso(int cantidadVasos, int contenido)
    {
        if (cantidadVasos < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidadVasos), "La cantidad de vasos no puede ser negativa.");
        }

        if (contenido <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(contenido), "El contenido del vaso debe ser mayor que cero.");
        }

        CantidadVasos = cantidadVasos;
        Contenido = contenido;
    }

    public void SetCantidadVasos(int cantidadVasos)
    {
        if (cantidadVasos < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidadVasos), "La cantidad de vasos no puede ser negativa.");
        }

        CantidadVasos = cantidadVasos;
    }

    public int GetCantidadVasos()
    {
        return CantidadVasos;
    }

    public void SetContenido(int contenido)
    {
        if (contenido <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(contenido), "El contenido del vaso debe ser mayor que cero.");
        }

        Contenido = contenido;
    }

    public int GetContenido()
    {
        return Contenido;
    }

    public bool HasVasos(int cantidadDeVasos)
    {
        return cantidadDeVasos > 0 && CantidadVasos >= cantidadDeVasos;
    }

    public void GiveVasos(int cantidadDeVasos)
    {
        if (cantidadDeVasos <= 0)
        {
            return;
        }

        CantidadVasos -= cantidadDeVasos;
    }
}
