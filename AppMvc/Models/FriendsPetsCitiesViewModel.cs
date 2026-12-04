using Models.DTO;

namespace AppMvc.Models;

public record CityCount(string City, int FriendCount, int PetCount);
public class FriendsPetsCitiesViewModel
{
    public GstUsrInfoAllDto? Info { get; set; }
    public List<CityCount>? CityCounts { get; set; }
    public string? Country { get; set; }
}