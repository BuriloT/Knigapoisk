using Microsoft.AspNetCore.Components.Forms;

namespace Web.Client.Models;

public class AddBookVm
{
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public IBrowserFile? ImageFile { get; set; }
    public IBrowserFile? BookFile { get; set; }
}