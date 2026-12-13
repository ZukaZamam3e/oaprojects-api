using OAProjects.Models.ShowLogger.Models.VinylRecord;

namespace OAProjects.Models.ShowLogger.Responses.VinylRecord;

public class VinylRecordLoadResponse
{
    public IEnumerable<VinylRecordModel> VinylRecords { get; set; }

    public int Count { get; set; }
}
