using Models.DTO;

namespace AppMvc.Models;

public record CountryCount(string Country, int Count);
public class FriendsOverviewViewModel
{
    public GstUsrInfoAllDto? Info { get; set; }
    public List<CountryCount>? CountryCounts { get; set; }
}