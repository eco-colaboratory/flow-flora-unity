using System.Threading.Tasks;

namespace EcoGame.Garden.Application.Interfaces
{
    /// <summary>
    /// Base interface for Garden Use Cases.
    /// Follows the Command pattern or Use Case pattern for Clean Architecture.
    /// </summary>
    public interface IGardenUseCase<TRequest, TResponse>
    {
        Task<TResponse> ExecuteAsync(TRequest request);
    }
}
