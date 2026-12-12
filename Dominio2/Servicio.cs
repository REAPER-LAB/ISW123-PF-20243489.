using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ISW123_PF_20243489.Modelos;

public abstract class Servicio : ICotizable, IComparable<Servicio>
{
    private string _codigo = "";
    private string _nombre = "";
    private decimal _precio;

    public string Codigo
    {
        get => _codigo;
        set => _codigo = !string.IsNullOrWhiteSpace(value) ? value.Trim()
            : throw new ArgumentException("El código es obligatorio.");
    }

    public string Nombre
    {
        get => _nombre;
        set => _nombre = !string.IsNullOrWhiteSpace(value) ? value.Trim()
            : throw new ArgumentException("El nombre es obligatorio.");
    }

    public decimal Precio
    {
        get => _precio;
        set => _precio = value > 0 ? value
            : throw new ArgumentException("El precio debe ser mayor que cero.");
    }

    protected Servicio(string codigo, string nombre, decimal precio)
    {
        Codigo = codigo;
        Nombre = nombre;
        Precio = precio;
    }

    public abstract decimal CalcularSubtotal(int cantidad);

    public int CompareTo(Servicio? otro) =>
        otro is null ? 1 : Precio.CompareTo(otro.Precio);

    public override string ToString() => $"{Codigo} - {Nombre}";
}