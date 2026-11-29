namespace Domain.Filters;

public class PositionFilter
{
    public string? Title { get; set; }
    public Decimal? MinSalery { get; set; }
    public Decimal? MaxSalery { get; set; }

    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
