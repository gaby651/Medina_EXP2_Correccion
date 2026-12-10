using Juegoteca.Biblioteca.Modelos;

namespace Juegoteca.Biblioteca.Gestores;

public class BusquedaBinaria
{
    public static int BuscarPorTitulo(List<Videojuego> juegosDisponibles, string titulo)
    {
        if (juegosDisponibles == null || juegosDisponibles.Count == 0 || string.IsNullOrWhiteSpace(titulo))
        {
            return -1;
        }

        // Creamos la copia y la ordenamos manualmente (Bubble Sort) sin OrderBy
        var copia = new List<Videojuego>(juegosDisponibles);
        for (int i = 0; i < copia.Count - 1; i++)
        {
            for (int j = 0; j < copia.Count - 1 - i; j++)
            {
                if (string.Compare(copia[j].Titulo, copia[j + 1].Titulo, StringComparison.OrdinalIgnoreCase) > 0)
                {
                    var temp = copia[j];
                    copia[j] = copia[j + 1];
                    copia[j + 1] = temp;
                }
            }
        }

        int izq = 0;
        int der = copia.Count - 1;

        while (izq <= der)
        {
            int medio = izq + (der - izq) / 2;
            int comparacion = string.Compare(copia[medio].Titulo, titulo, StringComparison.OrdinalIgnoreCase);

            if (comparacion == 0)
            {
                // Retornamos el índice correspondiente en la lista original
                return juegosDisponibles.IndexOf(copia[medio]);
            }
            if (comparacion < 0)
            {
                izq = medio + 1;
            }
            else
            {
                der = medio - 1;
            }
        }

        return -1; // No encontrado
    }
}