using System.ComponentModel.DataAnnotations;

namespace AppMvc.Models;

public class SeedViewModel
{
    public int NrOfFriends { get; set; }

    [Required]
    public int NrOfItemsToSeed { get; set; } = 50;

    public bool RemoveSeeds { get; set; } = true;
}