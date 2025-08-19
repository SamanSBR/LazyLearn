using LazyLearn.DataLayer.DataBase.Context;
using LazyLearn.DataLayer.DataBase.DomainClasses;
using LazyLearn.DataLayer.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace LazyLearn.DataLayer.Services
{
    public class PermissionService : IPermissionService
    {
        private LazyLearnContext _db;

        public PermissionService(LazyLearnContext context)
        {
            _db = context;
        }
        public List<Role> GetRoles()
        {
            return _db.Roles.ToList();
        }

        public void AddRolesToUser(List<int> roleIds, int userId)
        {
            foreach (int roleId in roleIds)
            {
                _db.UserRoles.Add(new UserRole()
                {
                    RoleId = roleId,
                    UserId = userId
                });
            }

            _db.SaveChanges();
        }
        public void EditRolesUser(int userId, List<int> rolesId)
        {
            //Delete All Roles User
            _db.UserRoles.Where(r => r.UserId == userId).ToList().ForEach(r => _db.UserRoles.Remove(r));

            //Add New Roles
            AddRolesToUser(rolesId, userId);
        }

        public bool UserHasPermission(int permissionId, string userName)
        {
            int userId = _db.Users.Where(u => u.UserName == userName).Select(u => u.UserId).SingleOrDefault();
            List<int> userRoles = _db.UserRoles.Where(u => u.UserId == userId).Select(u => u.RoleId).ToList();
            if (userRoles == null)
                return false;
            List<int> userPermissionsId = new List<int>();
            foreach (var role in userRoles)
            {
                var permisionIds = _db.RolePermissions.Where(r => r.RoleId == role).Select(r => r.PermissionId).ToList();
                userPermissionsId.AddRange(permisionIds);
            }

            foreach (var permission in userPermissionsId)
                if (permission == permissionId)
                    return true;
            return false;

        }

        public bool UserHasPermission(int permissionId, int userId)
        {
            List<int> userRoles = _db.UserRoles.Where(u => u.UserId == userId).Select(u => u.RoleId).ToList();
            if (userRoles == null)
                return false;
            List<int> rolePermissions = _db.RolePermissions.Where(r => r.RolePermissionId == permissionId).Select(p => p.RoleId).ToList();
            return rolePermissions.Any(p => userRoles.Contains(p));
        }
    }
}
