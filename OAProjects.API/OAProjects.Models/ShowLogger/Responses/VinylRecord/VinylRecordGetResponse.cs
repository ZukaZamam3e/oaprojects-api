using OAProjects.Models.ShowLogger.Models.VinylRecord;

namespace OAProjects.Models.ShowLogger.Responses.VinylRecord;

public class VinylRecordGetResponse
{
    public IEnumerable<VinylRecordModel> VinylRecords { get; set; }

    public int Count { get; set; }
}
