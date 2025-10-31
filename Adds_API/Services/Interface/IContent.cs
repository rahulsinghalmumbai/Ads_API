using Adds_API.Entities;

namespace Adds_API.Services.Interface
{
    public interface IContent
    {
        Task<ResponseEntity> AddContent(ContentEntity ads);

        Task<ResponseEntity> GetContent(long? id);
    }
}
