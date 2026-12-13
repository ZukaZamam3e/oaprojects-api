namespace OAProjects.Models.ShowLogger.Models.VinylRecord;

public class VinylRecordModel
{
    public int VinylRecordId { get; set; }
    public int UserId { get; set; }
    public string Artist { get; set; }
    public string AlbumTitle { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public decimal? CostAmt { get; set; }
    public string? Notes { get; set; }
}
