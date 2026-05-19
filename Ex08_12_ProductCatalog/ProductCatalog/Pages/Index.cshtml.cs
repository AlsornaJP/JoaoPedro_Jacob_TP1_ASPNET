using Microsoft.AspNetCore.Mvc.RazorPages;
using ProductCatalog.Models;

namespace ProductCatalog.Pages;

public class IndexModel : PageModel
{
    public List<Product> Products { get; set; } =
    [
        new Product { Name = "Notebook Gamer Pro",        Price = 4_599.90m },
        new Product { Name = "Mouse Sem Fio Ergonômico",  Price =   159.90m },
        new Product { Name = "Teclado Mecânico RGB",      Price =   349.90m }
    ];
}
