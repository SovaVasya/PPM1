using System.Collections.Generic;

namespace PPM1.Models
{
    public class Sportsman
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int Birthday { get; set; }
        public string? Team { get; set; }
        public string? Rank { get; set; }
        public int Age { get; set; }
        public int SportsCount { get; set; }
        public List<Result>? Results { get; set; }
    }

    public class Result
    {
        public string? CompetitionName { get; set; }
        public string? CompetitionDate { get; set; }
        public string? SportName { get; set; }
        public string? Performance { get; set; }
        public int? Place { get; set; }
    }
}