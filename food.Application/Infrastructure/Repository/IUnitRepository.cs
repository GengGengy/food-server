using food.Domain.Entities;
using food.Domain.Enum;

namespace food.Application.Infrastructure.Repository
{
    public interface IUnitRepository
    {
        Task<List<Unit>> GetUnitListByLastIdAsync(Guid spaceId, int pageSize, DateTimeOffset? lastCreateTime = default, Guid? lastId = default,
            bool? isDelete = null, string search = null, CancellationToken ct = default);

        Task<Unit> AddUnitAsync(Guid spaceId, string name, UnitKind unitKind, CancellationToken ct = default);

        Task<Unit?> DeleteUnitAsync(Guid unitId, CancellationToken ct = default);
    }
}
