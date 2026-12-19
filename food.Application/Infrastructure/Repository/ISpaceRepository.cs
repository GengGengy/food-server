using food.Application.Contracts.Requests.Space;
using food.Domain.Entities;
using food.Domain.Enum;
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
        /// <param name="pageSize"></param>
        /// <param name="lastCreateTime"></param>
        /// <param name="lastId"></param>
        /// <param name="isDelete"></param>
        /// <param name="onlyTheUser"></param>
        /// <param name="theUserId"></param>
        /// <param name="search"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<List<Space>> GetSpaceListByLastIdAsync(int pageSize, DateTimeOffset? lastCreateTime = default, Guid? lastId = default,
            bool? isDelete = null, bool onlyTheUser = false, Guid theUserId = default, string search = null, CancellationToken ct = default);

        /// <summary>
        /// 根据id获取space详细数据
        /// </summary>
        /// <param name="spaceId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<Space> GetSpaceByIdAsync(Guid spaceId, CancellationToken ct = default);

        /// <summary>
        /// 添加空间数据
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="name"></param>
        /// <param name="description"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<Space> AddSpaceAsync(Guid userId, CreateSpaceModel createSpaceModel, CancellationToken ct = default);

        /// <summary>
        /// 修改空间数据
        /// </summary>
        /// <param name="spaceId"></param>
        /// <param name="modifySpaceModel"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<Space> ModifySpaceAsync(Guid spaceId, ModifySpaceModel modifySpaceModel, CancellationToken ct = default);

        /// <summary>
        /// 删除空间数据
        /// </summary>
        /// <param name="spaceId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<Space> DeleteSpaceAsync(Guid spaceId, CancellationToken ct = default);

        /// <summary>
        /// 恢复空间数据
        /// </summary>
        /// <param name="spaceId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<Space> RestoreSpace(Guid spaceId, CancellationToken ct = default);

        /// <summary>
        /// 根据空间和用户id获取用户角色
        /// </summary>
        /// <param name="spaceId"></param>
        /// <param name="userId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<UserRole> GetSpaceMemberRoleBySpaceIdAndUserId(Guid spaceId, Guid userId, CancellationToken ct = default);


        /// <summary>
        /// 新增空间成员
        /// </summary>
        /// <param name="spaceId"></param>
        /// <param name="userId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<SpaceMember> AddSpaceMemberAsync(Guid spaceId, Guid userId, UserRole userRole, CancellationToken ct = default);
    }
}
