using System;

namespace ISW123_PF_20243489.Modelos;

public class ServicioAcabado : Servicio
{
    public ServicioAcabado(string codigo, string nombre, decimal precio)
        : base(codigo, nombre, precio) { }

    public override decimal CalcularSubtotal(int cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad debe ser mayor que cero.");

        return Precio * cantidad;
    }
}