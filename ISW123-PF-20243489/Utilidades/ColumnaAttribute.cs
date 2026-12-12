using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISW123_PF_20243489.Utilidades;

[AttributeUsage(AttributeTargets.Property)]
public class ColumnaAttribute : Attribute
{
    public string Titulo { get; }
    public int Orden { get; }

    public ColumnaAttribute(string titulo, int orden)
    {
        Titulo = titulo;
        Orden = orden;
    }
}