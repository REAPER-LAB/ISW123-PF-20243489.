using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Reflection;
using System.Text;

namespace ISW123_PF_20243489.Utilidades;

public class ReporteTabla<T>
{
    public string Generar(IEnumerable<T> filas)
    {
        var columnas = typeof(T).GetProperties()
            .Select(p => (Prop: p, Attr: p.GetCustomAttribute<ColumnaAttribute>()))
            .Where(c => c.Attr is not null)
            .OrderBy(c => c.Attr!.Orden)
            .ToList();

        var celdas = filas
            .Select(f => columnas.Select(c => Formatear(c.Prop.GetValue(f))).ToArray())
            .ToList();

        var anchos = columnas
            .Select((c, i) => Math.Max(c.Attr!.Titulo.Length,
                celdas.Count == 0 ? 0 : celdas.Max(f => f[i].Length)))
            .ToArray();

        var sb = new StringBuilder();
        sb.AppendLine(string.Join("  ",
            columnas.Select((c, i) => c.Attr!.Titulo.PadRight(anchos[i]))));
        sb.AppendLine(new string('-', anchos.Sum() + 2 * (anchos.Length - 1)));

        foreach (var fila in celdas)
        {
            sb.AppendLine(string.Join("  ",
                fila.Select((valor, i) => valor.PadRight(anchos[i]))));
        }

        return sb.ToString();
    }

    private static string Formatear(object? valor) => valor switch
    {
        decimal d => d.ComoPesos(),
        DateTime f => f.ToString("dd/MM/yyyy", Extensiones.Cultura),
        null => "",
        _ => valor.ToString() ?? ""
    };
}