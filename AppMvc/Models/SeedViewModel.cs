using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace AppMvc.Models;

public class SeedViewModel
{
    public int NrOfFriends { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Ange antal vänner att seeda")]
    public int NrOfItemsToSeed { get; set; } = 10;

    [BindProperty]
    public bool RemoveSeeds { get; set; } = true;
}