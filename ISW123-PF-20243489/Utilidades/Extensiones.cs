using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Globalization;

namespace ISW123_PF_20243489.Utilidades;

public static class Extensiones
{
    public static readonly CultureInfo Cultura = new("es-DO");

    public static string ComoPesos(this decimal monto) =>
        monto.ToString("C2", Cultura);

    public static bool ContieneIgnorandoMayusculas(this string texto, string buscado) =>
        texto.Contains(buscado, StringComparison.OrdinalIgnoreCase);
}