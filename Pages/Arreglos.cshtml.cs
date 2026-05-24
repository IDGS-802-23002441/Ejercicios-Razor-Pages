using Microsoft.AspNetCore.Mvc.RazorPages;
namespace ProgramasRazor.Pages
{
    public class ArreglosModel : PageModel
    {
    public List<int> Numeros { get; set; } = new();
    public List<int> Ordenados { get; set; } = new();
    public int Suma { get; set; }
    public double Promedio { get; set; }
    public string Moda { get; set; } = "";
    public double Mediana { get; set; }
    public void OnPost()
        {
            Random rnd = new Random();

            Numeros = new List<int>();

            for (int i = 0; i < 20; i++)
            {
                Numeros.Add(rnd.Next(0, 101));
            }

            Suma = Numeros.Sum();

            Promedio = Numeros.Average();

            Ordenados = Numeros.OrderBy(x => x).ToList();

            var grupos = Numeros
                .GroupBy(x => x)
                .OrderByDescending(g => g.Count())
                .ToList();

            int max = grupos.First().Count();

            Moda = string.Join(", ", grupos
                .Where(g => g.Count() == max)
                .Select(g => g.Key));

            int mitad = Ordenados.Count / 2;
            Mediana = (Ordenados[mitad - 1] + Ordenados[mitad]) / 2.0;
        }
    }
}