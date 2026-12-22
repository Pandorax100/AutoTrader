using Pandorax.AutoTrader.Api.Images;
using Pandorax.AutoTrader.Api.Notifications;
using Pandorax.AutoTrader.Api.Stock;
using Pandorax.AutoTrader.Api.Stock.Read;
using Pandorax.AutoTrader.Api.Stock.Update;
using Pandorax.AutoTrader.Api.Vehicles;

namespace Pandorax.AutoTrader.Services;

public interface IAutoTraderService
{
    AutoTraderNotification? ParseNotificationJson(string json);

    /// <summary>
    /// Retrieves stock records and optionally searches by the given parameters.
    /// </summary>
    /// <param name="parameters">The search parameters to use in the vehicle search.</param>
    /// <returns>
    /// A task representing the asynchronous operation. The result of the task is an object containing the total number
    /// of records and a list of the records on the current page.
    /// </returns>
    Task<StockListResult> GetStockAsync(StockSearchParameters parameters);

    /// <summary>
    /// Finds the specified stock item by id.
    /// </summary>
    /// <param name="advertiserId">This dealer's advertiser id.</param>
    /// <param name="stockId">The id of the vehicle.</param>
    /// <returns>
    /// A task representing the asynchronous operation. The result of the task is the vehicle matching the given
    /// <paramref name="stockId"/>, or null if one was not found.
    /// </returns>
    async Task<AutoTraderVehicleData?> FindStockByIdAsync(int advertiserId, string stockId)
    {
        ArgumentNullException.ThrowIfNull(stockId);
        StockListResult vehicles = await GetStockAsync(new StockSearchParameters
        {
            AdvertiserId = advertiserId,
            StockId = stockId,
        });

        return vehicles.Results.FirstOrDefault();
    }

    /// <summary>
    /// Retrieves all stock records across all pages, optionally searching by the given parameters.
    /// </summary>
    /// <remarks>
    /// This method may make multiple call to the API across multiple pages to gather all stock results for the given search.
    /// </remarks>
    /// <param name="parameters">The search parameters to use in the vehicle search.</param>
    /// <returns>
    /// A task representing the asynchronous operation. The result of the task is an object containing the all
    /// the records on all pages.
    /// </returns>
    Task<List<AutoTraderVehicleData>> GetAllStockAsync(StockSearchParameters parameters);

    Task<UpdateStockResponse> CreateStockAsync(int advertiserId, AutoTraderVehicleUpdateRequest vehicle);
    Task<UpdateStockResponse> UpdateStockAsync(int advertiserId, string stockId, AutoTraderVehicleUpdateRequest vehicle);
    Task<UpdateStockResponse> RemoveStockItemAsync(int advertiserId, string stockId);

    Task<UploadImageResponse> UploadImageAsync(int advertiserId, Stream stream, string contentType, string fileName);

    /// <summary>
    /// Looks up a vehicle by its registration.
    /// </summary>
    /// <param name="advertiserId">This dealer's advertiser id.</param>
    /// <param name="vehicleRegistration">The registration to look up. Spaces are removed.</param>
    /// <param name="includeMots">Whether to include MOT tests.</param>
    /// <param name="includeFeatures">Whether to include the vehicle's features.</param>
    /// <param name="includeBasicVehicleCheck">Whether to include a basic vehicle check.</param>
    /// <param name="includeFullVehicleCheck">Whether to include a full vehicle check.</param>
    /// <returns>
    /// A task representing the asynchronous operation. The result of the task is AutoTrader's response, whose
    /// <see cref="VehicleListResult.Results"/> is empty if no vehicle was found.
    /// </returns>
    /// <exception cref="AutoTraderRequestException">AutoTrader rejected the request or failed to handle it.</exception>
    /// <exception cref="AutoTraderResponseException">AutoTrader's response wasn't in a format this package can read.</exception>
    Task<VehicleListResult> GetVehicleDataAsync(
        int advertiserId,
        string vehicleRegistration,
        bool includeMots = false,
        bool includeFeatures = false,
        bool includeBasicVehicleCheck = false,
        bool includeFullVehicleCheck = false);
}
