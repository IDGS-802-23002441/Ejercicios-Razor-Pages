using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProgramasRazor.Pages
{
    public class IMCModel : PageModel
    {
        [BindProperty]
        public double Peso { get; set; }

        [BindProperty]
        public double Altura { get; set; }

        public double IMC { get; set; }
        public string? Clasificacion { get; set; }
        public string? Imagen { get; set; }        public void OnPost()
        {
            IMC = Peso / (Altura * Altura);

            if (IMC < 18)
            {
                Clasificacion = "Peso Bajo";
                Imagen = "/img/bajo.jpg";
            }
            else if (IMC < 25)
            {
                Clasificacion = "Peso Normal";
                Imagen = "/img/normal.jpg";
            }
            else if (IMC < 27)
            {
                Clasificacion = "Sobrepeso";
                Imagen = "/img/sobrepeso.jpg";
            }
            else if (IMC < 30)
            {
                Clasificacion = "Obesidad Grado I";
                Imagen = "/img/obesidad1.jpg";
            }
            else if (IMC < 40)
            {
                Clasificacion = "Obesidad Grado II";
                Imagen = "/img/obesidad2.jpg";
            }
            else
            {
                Clasificacion = "Obesidad Grado III";
                Imagen = "/img/obesidad3.jpg";
            }

            IMC = Math.Round(IMC, 2);
        }
    }
}