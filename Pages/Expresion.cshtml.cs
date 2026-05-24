  using Microsoft.AspNetCore.Mvc;
  using Microsoft.AspNetCore.Mvc.RazorPages;
  
  namespace ProgramasRazor.Pages
  {
      public class ExpresionModel : PageModel
      {
          [BindProperty]
          public double A { get; set; }
  
          [BindProperty]
          public double B { get; set; }
  
          [BindProperty]
          public double X { get; set; }
  
          [BindProperty]
          public double Y { get; set; }
  
          [BindProperty]
          public int N { get; set; }
  
          public double Resultado { get; set; }
  
          public void OnPost()
          {
              Resultado = Math.Pow((A * X) + (B * Y), N);
          }
      }
  }