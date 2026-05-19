using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProductCatalog.Models;
using System.ComponentModel.DataAnnotations;

namespace ProductCatalog.Pages.Events;

public class CreateModel : PageModel
{

    private static Action<AppEvent>? OnEventCreated;

    static CreateModel()
    {
        OnEventCreated += LogEventCreation;
    }

    private static void LogEventCreation(AppEvent evt)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n[EVENTO CRIADO] {DateTime.Now:HH:mm:ss}");
        Console.ResetColor();
        Console.WriteLine($"  Título : {evt.Title}");
        Console.WriteLine($"  Data   : {evt.Date:dd/MM/yyyy}");
        Console.WriteLine($"  Local  : {evt.Location}\n");
    }

    [BindProperty]
    [Required(ErrorMessage = "O título é obrigatório.")]
    public string Titulo { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "A data é obrigatória.")]
    public DateTime Data { get; set; } = DateTime.Today;

    [BindProperty]
    [Required(ErrorMessage = "O local é obrigatório.")]
    public string Local { get; set; } = string.Empty;

    public bool Submitted { get; set; }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();

        var newEvent = new AppEvent { Title = Titulo, Date = Data, Location = Local };
        OnEventCreated?.Invoke(newEvent);

        Submitted = true;
        return Page();
    }
}
