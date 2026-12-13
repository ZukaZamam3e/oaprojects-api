using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OAProjects.Data.ShowLogger.Context;
using OAProjects.Store.ShowLogger.Stores;
using OAProjects.Store.ShowLogger.Stores.Interfaces;
using OAProjects.Models.ShowLogger.Models.Show;
using OAProjects.API.Validators.ShowLogger.Show;
using OAProjects.Models.ShowLogger.Requests.Friend;
using OAProjects.API.Validators.ShowLogger.Friend;
using OAProjects.Models.ShowLogger.Models.Friend;
using OAProjects.API.Validators.ShowLogger.WatchList;
using OAProjects.Models.ShowLogger.Requests.WatchList;
using OAProjects.Models.ShowLogger.Models.WatchList;
using OAProjects.Models.ShowLogger.Models.Config;
using OAProjects.Models.ShowLogger.Models.Info;
using OAProjects.API.Validators.ShowLogger.Info;
using OAProjects.Models.ShowLogger.Responses.Info;
using OAProjects.API.Validators.ShowLogger.UnlinkedShows;
using OAProjects.Models.ShowLogger.Models.UnlinkedShow;
using OAProjects.Models.ShowLogger.Requests.Show;
using OAProjects.Models.ShowLogger.Models.Transaction;
using OAProjects.Models.ShowLogger.Requests.Transaction;
using OAProjects.API.Validators.ShowLogger.Transaction;
using OAProjects.API.Validators.ShowLogger.Book;
using OAProjects.Models.ShowLogger.Requests.Book;
using OAProjects.Models.ShowLogger.Models.Book;
using OAProjects.Models.ShowLogger.Models.Login;
using OAProjects.API.Validators.ShowLogger.Login;
using OAProjects.Models.ShowLogger.Models.WhatsNext;
using OAProjects.Models.ShowLogger.Requests.WhatsNext;
using OAProjects.API.Validators.ShowLogger.WhatsNext;
using OAProjects.API.Validators.ShowLogger.Watched;
using OAProjects.Models.ShowLogger.Models.Watched;
using OAProjects.Models.ShowLogger.Requests.Watched;
using TMDbLib.Client;
using OAProjects.Models.ShowLogger.Models.VinylRecord;
using OAProjects.Models.ShowLogger.Requests.VinylRecord;
using OAProjects.API.Validators.ShowLogger.VinylRecord;

namespace OAProjects.API.Setup;

public static class ShowLoggerSetup
{
    public static IServiceCollection AddShowLoggerDb(this IServiceCollection services, ConfigurationManager configuration)
    {
        string? showLoggerConnectionString = configuration.GetConnectionString("ShowLoggerConnection");
        services.AddDbContext<ShowLoggerDbContext>(m => m.UseMySql(showLoggerConnectionString, ServerVersion.AutoDetect(showLoggerConnectionString), m => m.MigrationsHistoryTable("__SL_EFMigrationsHistory")), ServiceLifetime.Transient);

        ApisConfig apisConfig = new ApisConfig();
        configuration.GetSection("Apis").Bind(apisConfig);
        services.AddSingleton(apisConfig);

        services.AddSingleton(sp =>
        {
            var apisConfig = sp.GetRequiredService<ApisConfig>();
            return new TMDbClient(apisConfig.TMDbAPIKey);
        });
        
        services.AddTransient<IShowStore, ShowStore>();
        services.AddTransient<IFriendStore, FriendStore>();
        services.AddTransient<IWatchListStore, WatchListStore>();
        services.AddTransient<ICodeValueStore, CodeValueStore>();
        services.AddTransient<IInfoStore, InfoStore>();
        services.AddTransient<IUnlinkedShowStore, UnlinkedShowStore>();
        services.AddTransient<ITransactionStore, TransactionStore>();
        services.AddTransient<IStatStore, StatStore>();
        services.AddTransient<IBookStore, BookStore>();
        services.AddTransient<IFriendHistoryStore, FriendHistoryStore>();
        services.AddTransient<ILoginStore, LoginStore>();
        services.AddTransient<IWhatsNextStore, WhatsNextStore>();
        services.AddTransient<IWatchedStore, WatchedStore>();
        services.AddTransient<IVinylRecordStore, VinylRecordStore>();

        services.AddScoped<IValidator<ShowModel>, ShowValidator>();
        services.AddScoped<IValidator<ShowTransactionModel>, ShowTransactionValidator>();
        services.AddScoped<IValidator<ShowIdRequest>, ShowIdValidator>();
        services.AddScoped<IValidator<AddRangeModel>, AddRangeValidator>();
        services.AddScoped<IValidator<ShowAddNextEpisodeRequest>, ShowAddNextEspisodeValidator>();
        services.AddScoped<IValidator<AddWatchFromSearchModel>, AddWatchFromSearchValidator>();

        services.AddScoped<IValidator<TransactionModel>, TransactionValidator>();
        services.AddScoped<IValidator<TransactionIdRequest>, TransactionIdValidator>();

        services.AddScoped<IValidator<FriendIdRequest>, FriendIdValidator>();
        services.AddScoped<IValidator<FriendRequestIdRequest>, FriendRequestIdValidator>();
        services.AddScoped<IValidator<AddFriendModel>, AddFriendValidator>();

        services.AddScoped<IValidator<WatchListIdRequest>, WatchListIdValidator>();
        services.AddScoped<IValidator<WatchListMoveToShowsRequest>, WatchListMoveToShowsValidator>();
        services.AddScoped<IValidator<WatchListModel>, WatchListValidator>();
        services.AddScoped<IValidator<AddWatchListFromSearchModel>, AddWatchListFromSearchValidator>();

        services.AddScoped<IValidator<InfoApiSearchModel>, InfoApiSearchValidator>();
        services.AddScoped<IValidator<InfoApiDownloadModel>, InfoApiDownloadValidator>();
        services.AddScoped<IValidator<TvInfoIdRequest>, TvInfoIdValidator>();
        services.AddScoped<IValidator<MovieInfoIdRequest>, MovieInfoIdValidator>();

        services.AddScoped<IValidator<UpdateUnlinkedNameModel>, UpdateUnlinkedNameValidator>();
        services.AddScoped<IValidator<LinkShowModel>, LinkShowValidator>();

        services.AddScoped<IValidator<BookModel>, BookValidator>();
        services.AddScoped<IValidator<BookIdRequest>, BookIdValidator>();

        services.AddScoped<IValidator<UserPrefModel>, UserPrefValidator>();

        services.AddScoped<IValidator<WhatsNextWatchEpisodeModel>, WhatsNextSubValidator>();
        services.AddScoped<IValidator<WhatsNextSubIdRequest>, WhatsNextSubIdValidator>();
        services.AddScoped<IValidator<CreateSubscriptionModel>, CreateSubscriptionValidator>();
        services.AddScoped<IValidator<WhatsNextWatchEpisodeRequest>, WhatsNextWatchEpisodeValidator>();

        services.AddScoped<IValidator<CreateWatchedModel>, CreateWatchedValidator>();
        services.AddScoped<IValidator<WatchedIdRequest>, WatchedIdValidator>();
        services.AddScoped<IValidator<WatchedModel>, WatchedValidator>();

        services.AddScoped<IValidator<VinylRecordModel>, VinylRecordValidator>();
        services.AddScoped<IValidator<VinylRecordIdRequest>, VinylRecordIdValidator>();

        return services;
    }
}
