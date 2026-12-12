using System;

namespace ISW123_PF_20243489.Modelos;

public class ServicioImpresion : Servicio
{
    public ServicioImpresion(string codigo, string nombre, decimal precio)
        : base(codigo, nombre, precio) { }

    public override decimal CalcularSubtotal(int cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad debe ser mayor que cero.");

        decimal descuento = cantidad switch
        {
            >= 500 => 0.15m,
            >= 100 => 0.10m,
            _ => 0m
        };

        return Math.Round(Precio * cantidad * (1 - descuento), 2);
    }
}