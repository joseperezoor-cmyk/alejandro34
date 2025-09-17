
using System;

namespace GestorEstudiantes.Clases
{
    public class Estudiante
    {
        public string Nombre { get; set; } = "";
        public int Edad { get; set; }
        public double Nota1 { get; set; }
        public double Nota2 { get; set; }
        public double Nota3 { get; set; }
        public string Genero { get; set; } = "";
        public string Actividades { get; set; } = "";  

        
        public double Promedio => Math.Round((Nota1 + Nota2 + Nota3) / 3.0, 2);
        public string Estado => Promedio >= 3.0 ? "Aprobado" : "Reprobado";

        
        public string ToCsvRow()
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            return string.Join(",",
               Nombre,
               Edad.ToString(),
               Nota1.ToString(inv),
               Nota2.ToString(inv),
               Nota3.ToString(inv),
               Genero,
               Actividades
            );
        }

        
        public static Estudiante FromCsvRow(string[] campos)
        {
            var e = new Estudiante();
            if (campos.Length < 5) return e;

            e.Nombre = campos[0];
            int.TryParse(campos[1], out int edad); e.Edad = edad;

            var inv = System.Globalization.CultureInfo.InvariantCulture;
            double.TryParse(campos[2], System.Globalization.NumberStyles.Any, inv, out double n1);
            double.TryParse(campos[3], System.Globalization.NumberStyles.Any, inv, out double n2);
            double.TryParse(campos[4], System.Globalization.NumberStyles.Any, inv, out double n3);

            e.Nota1 = n1; e.Nota2 = n2; e.Nota3 = n3;

            if (campos.Length > 5) e.Genero = campos[5];
            if (campos.Length > 6) e.Actividades = campos[6];

            return e;
        }
    }
}
