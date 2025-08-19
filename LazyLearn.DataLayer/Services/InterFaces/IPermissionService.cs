using LazyLearn.DataLayer.DataBase.DomainClasses;
using System.Collections.Generic;

namespace LazyLearn.DataLayer.Services.Interfaces
{
    public interface IPermissionService
    {
        #region Roles

        List<Role> GetRoles();
        void AddRolesToUser(List<int> roleIds, int userId);
        public void EditRolesUser(int userId, List<int> rolesId);
        bool UserHasPermission(int permissionId, string userName);
        bool UserHasPermission(int permissionId, int userId);
        #endregion
    }
}
