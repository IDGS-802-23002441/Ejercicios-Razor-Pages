using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;

namespace ProgramasRazor.Pages
{
    public class CesarModel : PageModel
    {
        [BindProperty]
        public string? Mensaje { get; set; }
        [BindProperty]
        public int N { get; set; }

        public string? Resultado { get; set; }

        private string Procesar(string texto, int desplazamiento)
        {
            StringBuilder sb = new StringBuilder();

        foreach (char c in (texto ?? "").ToUpper())
            {
                if (char.IsLetter(c))
                {
                    char inicio = 'A';
                    char nueva = (char)((((c - inicio) + desplazamiento + 26) % 26) + inicio);
                    sb.Append(nueva);
                }
                else
                {
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }

        public void OnPostCodificar()
        {
            Resultado = Procesar(Mensaje, N);
        }

        public void OnPostDecodificar()
        {
            Resultado = Procesar(Mensaje, -N);
        }
    }
}