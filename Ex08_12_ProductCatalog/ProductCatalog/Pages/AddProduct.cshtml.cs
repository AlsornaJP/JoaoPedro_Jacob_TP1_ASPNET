using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace ProductCatalog.Pages;

public class AddProductModel : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [Display(Name = "Nome do Produto")]
    public string ProductName { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "O preço é obrigatório.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser positivo.")]
    [Display(Name = "Preço")]
    public decimal ProductPrice { get; set; }

    public bool Submitted { get; set; }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();
        Submitted = true;
        return Page();
    }
}
