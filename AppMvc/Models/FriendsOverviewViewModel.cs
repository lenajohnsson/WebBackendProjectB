using Models.DTO;

namespace AppMvc.Models;

public record CountryFriendCount(string Country, int FriendCount);
public class FriendsOverviewViewModel
{
    public GstUsrInfoAllDto? Info { get; set; }
    public List<CountryFriendCount>? CountryFriendCounts { get; set; }
}