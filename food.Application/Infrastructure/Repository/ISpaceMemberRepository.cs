using food.Domain.Entities;
using food.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace food.Application.Infrastructure.Repository
{
    public interface ISpaceMemberRepository
    {
        /// <summary>
        /// 根据空间和用户id获取用户角色
        /// </summary>
        Task<UserRole> GetSpaceMemberRoleBySpaceIdAndUserId(Guid spaceId, Guid userId, CancellationToken ct = default);

        /// <summary>
        /// 根据空间与成员id获取有效成员（含用户信息），供业务校验使用
        /// </summary>
        Task<SpaceMember?> GetSpaceMemberByIdAsync(Guid spaceId, Guid spaceMemberId, CancellationToken ct = default);

        /// <summary>
        /// 统计空间有效管理员数量
        /// </summary>
        Task<int> CountOwnersAsync(Guid spaceId, CancellationToken ct = default);

        /// <summary>
        /// 根据条件获取空间成员分页
        /// </summary>
        Task<List<SpaceMember>> GetSpaceMemberListByLastIdAsync(int pageSize, Guid spaceId, string search, DateTimeOffset? lastCreateTime = default, Guid? lastId = default,
            bool? isDelete = null, CancellationToken ct = default);

        /// <summary>
        /// 添加空间成员
        /// </summary>
        Task<SpaceMember> AddSpaceMemberAsync(Guid spaceId, Guid userId, UserRole userRole, CancellationToken ct = default);

        /// <summary>
        /// 修改空间成员备注（任意空间成员可操作，备注归属于当前操作人）
        /// </summary>
        Task<SpaceMember> ModifySpaceMemberNoteAsync(Guid spaceId, Guid spaceMemberId, Guid authorId, string? note, CancellationToken ct = default);

        /// <summary>
        /// 修改空间成员权限（仅空间管理员可操作）
        /// </summary>
        Task<SpaceMember> ModifySpaceMemberPermissionAsync(Guid spaceId, Guid spaceMemberId, bool canManage, CancellationToken ct = default);

        /// <summary>
        /// 删除空间成员
        /// </summary>
        Task<SpaceMember> DeleteSpaceMemberAsync(Guid spaceId, Guid spaceMemberId, CancellationToken ct = default);

        /// <summary>
        /// 根据空间和作者获取备注
        /// </summary>
        /// <param name="spaceId"></param>
        /// <param name="authorId"></param>
        /// <param name="ct"></param>
        /// <param name="targetIds">可选：仅查询指定成员（TargetId）的备注</param>
        /// <returns></returns>
        Task<List<SpaceMemberNote>> GetSpaceMemberNoteBySpaceAndUserIdAsync(Guid spaceId, Guid authorId, CancellationToken ct = default, IEnumerable<Guid>? targetIds = null);

        /// <summary>
        /// 获取当前作者对指定成员的备注
        /// </summary>
        Task<SpaceMemberNote?> GetSpaceMemberNoteAsync(Guid spaceId, Guid authorId, Guid targetId, CancellationToken ct = default);

        /// <summary>
        /// 根据空间Id获取全部空间成员
        /// </summary>
        /// <param name="spaceId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<List<Guid>> GetAllUserIdBySpaceIdSync(IEnumerable<Guid> spaceId, CancellationToken ct = default);
    }
}
