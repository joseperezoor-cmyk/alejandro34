using System;
using System.Collections.Generic;

namespace GestorEstudiantes.Clases
{
    public class ArregloEstudiantes
    {
        // Cabeceras de las columnas
        public readonly string[] Header = { "Nombre", "Edad", "Nota1", "Nota2", "Nota3", "Genero", "Actividades" };

        // Arreglo bidimensional (filas x columnas)
        private string[,] rows;

        public ArregloEstudiantes()
        {
            rows = new string[0, Header.Length]; // empieza vacío
        }

        public int Count => rows.GetLength(0);

        // Agregar estudiante
        public void Add(Estudiante e)
        {
            int n = Count;
            var tmp = new string[n + 1, Header.Length];

            // Copiar datos existentes
            for (int i = 0; i < n; i++)
                for (int j = 0; j < Header.Length; j++)
                    tmp[i, j] = rows[i, j];

            // Agregar el nuevo
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            tmp[n, 0] = e.Nombre;
            tmp[n, 1] = e.Edad.ToString();
            tmp[n, 2] = e.Nota1.ToString(inv);
            tmp[n, 3] = e.Nota2.ToString(inv);
            tmp[n, 4] = e.Nota3.ToString(inv);
            tmp[n, 5] = e.Genero;
            tmp[n, 6] = e.Actividades;

            rows = tmp;
        }

        // Obtener estudiante por índice
        public Estudiante GetAt(int index)
        {
            if (index < 0 || index >= Count) return null;

            var e = new Estudiante();
            e.Nombre = rows[index, 0];
            int.TryParse(rows[index, 1], out int ed); e.Edad = ed;

            var inv = System.Globalization.CultureInfo.InvariantCulture;
            double.TryParse(rows[index, 2], System.Globalization.NumberStyles.Any, inv, out double n1);
            double.TryParse(rows[index, 3], System.Globalization.NumberStyles.Any, inv, out double n2);
            double.TryParse(rows[index, 4], System.Globalization.NumberStyles.Any, inv, out double n3);

            e.Nota1 = n1; e.Nota2 = n2; e.Nota3 = n3;
            e.Genero = rows[index, 5];
            e.Actividades = rows[index, 6];

            return e;
        }

        // Eliminar estudiante por índice
        public void RemoveAt(int index)
        {
            int n = Count;
            if (index < 0 || index >= n) return;

            var tmp = new string[n - 1, Header.Length];
            int ti = 0;

            for (int i = 0; i < n; i++)
            {
                if (i == index) continue; // saltar eliminado
                for (int j = 0; j < Header.Length; j++)
                    tmp[ti, j] = rows[i, j];
                ti++;
            }

            rows = tmp;
        }

        // Convertir a lista de objetos Estudiante
        public List<Estudiante> ToList()
        {
            var list = new List<Estudiante>();
            for (int i = 0; i < Count; i++) list.Add(GetAt(i));
            return list;
        }

        // Vaciar arreglo
        public void Clear() => rows = new string[0, Header.Length];
    }
}
