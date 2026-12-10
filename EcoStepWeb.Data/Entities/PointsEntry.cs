using EcoStepWeb.Data.Enumerations;
using System.ComponentModel.DataAnnotations;

namespace EcoStepWeb.Data.Entities;

public class PointsEntry : BaseEntity
{
    public PointsSource Source { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [StringLength(Constants.VERYSHORTSTRIGNLENGHT)]
    public string SupportKey { get; set; } = string.Empty;

    public int PointCount { get; set; }

    public int UserId { get; set; }
    public virtual User User { get; set; }
}
