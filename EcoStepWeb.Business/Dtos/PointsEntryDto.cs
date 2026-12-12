namespace EcoStepWeb.Business.Dtos;

public class PointsEntryDto
{
    public string Source { get; set; } = string.Empty;
    public string UniqueKey { get; set; } = string.Empty;
    public int Points { get; set; }
}