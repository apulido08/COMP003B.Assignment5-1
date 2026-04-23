using COMP003B.Assignment5.Models;

namespace COMP003B.Assignment5.Data
{
    public class MusicStore
    {
        public static List<Music> Music { get; } = new()
    {
        new Music {Id = 1, Name = "Slipknot", Price = 14.99m },
        new Music {Id = 2, Name = "Korn", Price = 22.99m },
        new Music {Id = 3, Name = "Deftones", Price = 40.99m }
    };
    }
}
