using OAProjects.Models.ShowLogger.Models.Book;
using OAProjects.Models.ShowLogger.Models.VinylRecord;
using OAProjects.Store.Stores.Interfaces;
using System.Linq.Expressions;

namespace OAProjects.Store.ShowLogger.Stores.Interfaces;

public interface IVinylRecordStore : IStore
{
    IEnumerable<VinylRecordModel> GetVinylRecords(Expression<Func<VinylRecordModel, bool>>? predicate = null);

    int CreateVinylRecord(int userId, VinylRecordModel model);

    int UpdateVinylRecord(int userId, VinylRecordModel model);

    bool DeleteVinylRecord(int userId, int vinylRecordId);
}
