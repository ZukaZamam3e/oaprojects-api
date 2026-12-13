using OAProjects.Data.ShowLogger.Context;
using OAProjects.Data.ShowLogger.Entities;
using OAProjects.Models.ShowLogger.Models.VinylRecord;
using OAProjects.Store.ShowLogger.Stores.Interfaces;
using System.Linq.Expressions;

namespace OAProjects.Store.ShowLogger.Stores;

public class VinylRecordStore(ShowLoggerDbContext context) : IVinylRecordStore
{
    private readonly ShowLoggerDbContext _context = context;

    public IEnumerable<VinylRecordModel> GetVinylRecords(Expression<Func<VinylRecordModel, bool>>? predicate = null)
    {
        IEnumerable<VinylRecordModel> query = _context.SL_VINYL_RECORD.Select(m => new VinylRecordModel
        {
            VinylRecordId = m.VINYL_RECORD_ID,
            UserId = m.USER_ID,
            Artist = m.ARTIST,
            AlbumTitle = m.ALBUM_TITLE,
            ReleaseDate = m.RELEASE_DATE,
            PurchaseDate = m.PURCHASE_DATE,
            CostAmt = m.COST_AMT,
            Notes = m.NOTES
        });

        if (predicate != null)
        {
            query = query.Where(predicate.Compile());
        }

        return query;
    }

    public int CreateVinylRecord(int userId, VinylRecordModel model)
    {
        SL_VINYL_RECORD entity = new SL_VINYL_RECORD
        {
            USER_ID = userId,
            ARTIST = model.Artist,
            ALBUM_TITLE = model.AlbumTitle,
            RELEASE_DATE = model.ReleaseDate,
            PURCHASE_DATE = model.PurchaseDate,
            COST_AMT = model.CostAmt,
            NOTES = model.Notes
        };

        _context.SL_VINYL_RECORD.Add(entity);
        _context.SaveChanges();
        int id = entity.VINYL_RECORD_ID;

        return id;
    }

    public int UpdateVinylRecord(int userId, VinylRecordModel model)
    {
        int result = 0;

        SL_VINYL_RECORD? entity = _context.SL_VINYL_RECORD.FirstOrDefault(m => m.VINYL_RECORD_ID == model.VinylRecordId && m.USER_ID == userId);

        if (entity != null)
        {
            entity.ARTIST = model.Artist;
            entity.ALBUM_TITLE = model.AlbumTitle;
            entity.RELEASE_DATE = model.ReleaseDate;
            entity.PURCHASE_DATE = model.PurchaseDate;
            entity.COST_AMT = model.CostAmt;
            entity.NOTES = model.Notes;
            _context.SL_VINYL_RECORD.Update(entity);
            result += _context.SaveChanges();
        }

        return result;
    }

    public bool DeleteVinylRecord(int userId, int vinylRecordId)
    {
        bool result = false;

        SL_VINYL_RECORD? entity = _context.SL_VINYL_RECORD.FirstOrDefault(m => m.VINYL_RECORD_ID == vinylRecordId && m.USER_ID == userId);

        if (entity != null)
        {
            _context.SL_VINYL_RECORD.Remove(entity);
            result = _context.SaveChanges() > 0;
        }

        return result;
    }
}
