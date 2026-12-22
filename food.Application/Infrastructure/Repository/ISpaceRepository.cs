using food.Application.Contracts.Requests.Space;
using food.Domain.Entities;
using food.Domain.Enum;
using food.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Application.Infrastructure.Repository
{
    public interface ISpaceRepository
    {
        /// <summary>
        /// 根据cursor和用户获取下一页空间数据
        /// </summary>
        Task<List<Space>> GetSpaceListByLastIdAsync(int pageSize, DateTimeOffset? lastCreateTime = default, Guid? lastId = default,
            bool? isDelete = null, Guid? theUserId = default, string search = null, CancellationToken ct = default);

        /// <summary>
        /// 根据id获取space详细数据
        /// </summary>
        Task<Space> GetSpaceByIdAsync(Guid spaceId, CancellationToken ct = default);

        /// <summary>
        /// 添加空间数据
        /// </summary>
        Task<Space> AddSpaceAsync(Guid userId, CreateSpaceModel createSpaceModel, CancellationToken ct = default);

        /// <summary>
        /// 修改空间数据
        /// </summary>
        Task<Space> ModifySpaceAsync(Guid spaceId, ModifySpaceModel modifySpaceModel, CancellationToken ct = default);

        /// <summary>
        /// 删除空间数据
        /// </summary>
        Task<Space> DeleteSpaceAsync(Guid spaceId, CancellationToken ct = default);

        /// <summary>
        /// 恢复空间数据
        /// </summary>
        Task<Space> RestoreSpace(Guid spaceId, CancellationToken ct = default);
    }
}
