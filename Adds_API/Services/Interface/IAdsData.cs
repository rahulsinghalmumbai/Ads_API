using Adds_API.Entities;

namespace Adds_API.Services.Interface
{
    public interface IAdsData
    {
        Task<ResponseEntity> AddAdsData(AdsEntity adsEntity);
        Task<ResponseEntity> GetAdsData(long? id);
    }
}
