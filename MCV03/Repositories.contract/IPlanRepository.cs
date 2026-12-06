using MCV03.Entities;

namespace MCV03.Repositories.contract
{
    public interface IPlanRepository
    {

        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
    }
}
