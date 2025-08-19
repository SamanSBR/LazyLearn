using LazyLearn.DataLayer.DataBase.Context;
using LazyLearn.DataLayer.DataBase.DomainClasses;
using LazyLearn.DataLayer.DataTransferObjects;
using LazyLearn.DataLayer.Services.InterFaces;
using LazyLearn.DataLayer.Utilities.Generators;
using LazyLearn.DataLayer.Utilities.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace LazyLearn.DataLayer.Services
{
    public class UserService : IUserService
    {
        private LazyLearnContext _db;
        public UserService(LazyLearnContext db)
        {
            _db = db;
        }
        public User GetUserById(int id)
        {
            return _db.Users.Where(u => u.UserId == id).SingleOrDefault();
        }
        public bool ActiveUser(User user)
        {
            try
            {
                user.IsActive = true;
                user.UserActiveCode = UniqCodeGenerator.GetActiveCode();
                _db.Users.Update(user);
                _db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public int GetUserIdByUserName(string userName)
        {

            return _db.Users.Single(u => u.UserName == userName).UserId;
        }
        public int AddUser(User user)
        {
            _db.Users.Add(user);
            _db.SaveChanges();
            return user.UserId;
        }
        public bool ChangedPassWord(ChangePasswordViewModel viewModel)
        {
            try
            {
                User user = GetUserByActiveCode(viewModel.ActiveCode);
                user.UserPassword = PasswordHelper.EncodePasswordMd5(viewModel.Password);
                user.UserActiveCode = UniqCodeGenerator.GetActiveCode();
                _db.Users.Update(user);
                _db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public SideBarUserPanelViewModel GetSideBarInformationById(int id)
        {
            var SideBarInformation = _db.Users.Where(u => u.UserId == id).Select(u => new SideBarUserPanelViewModel()
            { UserAvatar = u.UserAvatar, UserRegisterDate = u.UserRegisterDate, UserName = u.UserName, UserActiveCode = u.UserActiveCode }).Single();
            return SideBarInformation;
        }
        public string GetActiveCodeByEmail(string email)
        {
            return _db.Users.FirstOrDefault(u => u.UserEmail == email).UserActiveCode;
        }
        public User GetUserByActiveCode(string activeCode)
        {
            return _db.Users.Where(a => a.UserActiveCode == activeCode).FirstOrDefault();
        }

        public User GetUserByEmail(string email)
        {
            return _db.Users.Where(e => e.UserEmail == email).FirstOrDefault();
        }

        //public UserInformationViewModel GetUserInformationById(int id)
        //{
        //    var UserInformation = _db.Users.Include(u=>u.Wallets).Where(u => u.UserId == id).Select(u => new UserInformationViewModel()
        //    { UserRegisterDate = u.UserRegisterDate, UserName = u.UserName ,UserEmail=u.UserEmail,Wallet=u.Wallets.Sum(w=>w.Amount)}).Single();
        //    return UserInformation;
        //}
        public UserInformationViewModel GetUserInformationById(int userId)
        {
            var user = GetUserById(userId);
            UserInformationViewModel information = new UserInformationViewModel();
            information.UserName = user.UserName;
            information.UserEmail = user.UserEmail;
            information.UserRegisterDate = user.UserRegisterDate;
            information.Wallet = BalanceUserWallet(userId);

            return information;

        }
        public string GetUserNameById(int id)
        {
            return _db.Users.Where(u => u.UserId == id).Select(n => n.UserName).FirstOrDefault();
        }

        public UserForAdminViewModel GetUsersForAdmin(int pageId = 1, string filterEmail = "", string filterUserName = "")
        {
            IQueryable<User> result = _db.Users;

            if (!string.IsNullOrEmpty(filterEmail))
            {
                result = result.Where(u => u.UserEmail.Contains(filterEmail));
            }

            if (!string.IsNullOrEmpty(filterUserName))
            {
                result = result.Where(u => u.UserName.Contains(filterUserName));
            }

            // Show Item In Page
            int take = 20;
            int skip = (pageId - 1) * take;


            UserForAdminViewModel list = new UserForAdminViewModel();
            list.CurrentPage = pageId;
            list.PageCount = result.Count() / take;
            list.Users = result.OrderBy(u => u.UserRegisterDate).Skip(skip).Take(take).ToList();

            return list;

        }

        public bool IsExistEmail(string Email)
        {
            if (_db.Users.Any(u => u.UserEmail == Email))
                return true;
            return false;
        }

        public bool IsExistUserName(string userName)
        {
            if (_db.Users.Any(u => u.UserName == userName))
                return true;
            return false;
        }

        public User LogInUser(LogInViewModel logInModel)
        {
            return _db.Users.Where
                (e => e.UserEmail == logInModel.UserEmail &&
                e.UserPassword == PasswordHelper.EncodePasswordMd5(logInModel.UserPassword)).FirstOrDefault();
        }
        public int AddUserFromAdmin(CreateUserViewModel user)
        {
            User addUser = new User();
            addUser.UserPassword = PasswordHelper.EncodePasswordMd5(user.Password);
            addUser.UserActiveCode = UniqCodeGenerator.GetActiveCode();
            addUser.UserEmail = user.Email;
            addUser.IsActive = true;
            addUser.UserRegisterDate = DateTime.Now;
            addUser.UserName = user.UserName;

            #region Save Avatar

            if (user.UserAvatar != null)
            {
                string imagePath = "";
                addUser.UserAvatar = UniqCodeGenerator.GetAvatarName() + Path.GetExtension(user.UserAvatar.FileName);
                imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Avatars", addUser.UserAvatar);
                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    user.UserAvatar.CopyTo(stream);
                }
            }

            #endregion

            return AddUser(addUser);

        }
        public EditUserViewModel GetUserForShowInEditMode(int userId)
        {
            return _db.Users.Where(u => u.UserId == userId)
                .Select(u => new EditUserViewModel()
                {
                    UserId = u.UserId,
                    AvatarName = u.UserAvatar,
                    Email = u.UserEmail,
                    UserName = u.UserName,
                    UserRoles = u.UserRoles.Select(r => r.RoleId).ToList()
                }).Single();
        }
        public void EditUserFromAdmin(EditUserViewModel editUser)
        {
            User user = GetUserById(editUser.UserId);
            user.UserEmail = editUser.Email;
            if (!string.IsNullOrEmpty(editUser.Password))
            {
                user.UserPassword = PasswordHelper.EncodePasswordMd5(editUser.Password);
            }

            if (editUser.UserAvatar != null)
            {
                //Delete old Image
                if (editUser.AvatarName != "Defult.jpg")
                {
                    string deletePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Avatars", editUser.AvatarName);
                    if (File.Exists(deletePath))
                    {
                        File.Delete(deletePath);
                    }
                }

                //Save New Image
                user.UserAvatar = UniqCodeGenerator.GetAvatarName() + Path.GetExtension(editUser.UserAvatar.FileName);
                string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Avatars", user.UserAvatar);
                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    editUser.UserAvatar.CopyTo(stream);
                }
            }

            _db.Users.Update(user);
            _db.SaveChanges();
        }

        public int DeleteUserById(int id)
        {
            var user = GetUserById(id);
            user.IsDeleted = true;
            _db.Users.Update(user);
            _db.SaveChanges();
            return user.UserId;
        }
        public int BalanceUserWallet(string userName)
        {

            int userId = GetUserIdByUserName(userName);

            var enter = _db.Wallets
                .Where(w => w.UserId == userId && w.TypeId == 1 && w.IsPay)
                .Select(w => w.Amount).ToList();

            var exit = _db.Wallets
                .Where(w => w.UserId == userId && w.TypeId == 2)
                .Select(w => w.Amount).ToList();

            return (enter.Sum() - exit.Sum());
        }
        public List<WalletViewModel> GetWalletUser(string userName)
        {
            int userId = GetUserIdByUserName(userName);

            return _db.Wallets
                .Where(w => w.IsPay && w.UserId == userId)
                .Select(w => new WalletViewModel()
                {
                    Amount = w.Amount,
                    DateTime = w.CreateDate,
                    Description = w.Description,
                    Type = w.TypeId
                })
                .ToList();
        }
        public List<WalletViewModel> GetWalletUser(int userId)
        {


            return _db.Wallets
                .Where(w => w.IsPay && w.UserId == userId)
                .Select(w => new WalletViewModel()
                {
                    Amount = w.Amount,
                    DateTime = w.CreateDate,
                    Description = w.Description,
                    Type = w.TypeId
                })
                .ToList();
        }
        public Wallet GetWalletByWalletId(int walletId)
        {
            return _db.Wallets.Find(walletId);
        }

        public void UpdateWallet(Wallet wallet)
        {
            _db.Wallets.Update(wallet);
            _db.SaveChanges();
        }

        public int ChargeWallet(string userName, int amount, string description, bool isPay = false)
        {
            Wallet wallet = new Wallet()
            {
                Amount = amount,
                CreateDate = DateTime.Now,
                Description = description,
                IsPay = isPay,
                TypeId = 1,
                UserId = GetUserIdByUserName(userName)
            };
            return AddWallet(wallet);
        }
        public int ChargeWallet(int id, int amount, string description, bool isPay = false)
        {
            Wallet wallet = new Wallet()
            {
                Amount = amount,
                CreateDate = DateTime.Now,
                Description = description,
                IsPay = isPay,
                TypeId = 1,
                UserId = id
            };
            return AddWallet(wallet);
        }

        public int AddWallet(Wallet wallet)
        {
            _db.Wallets.Add(wallet);
            _db.SaveChanges();
            return wallet.WalletId;
        }

        public int BalanceUserWallet(int userId)
        {
            var Charged = _db.Wallets
         .Where(w => w.UserId == userId && w.TypeId == 1 && w.IsPay)
         .Select(w => w.Amount).ToList();

            var Buy = _db.Wallets
                .Where(w => w.UserId == userId && w.TypeId == 2)
                .Select(w => w.Amount).ToList();

            return (Charged.Sum() - Buy.Sum());
        }

        public async Task ChangeUserAvatar(EditProfileViewModel model)
        {
            try
            {
                User user = GetUserById(model.UserId);

                if (model.AvatarName != null)
                {
                    //Delete old Image
                    if (model.AvatarName != "Defult.jpg")
                    {
                        string deletePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot/Images/Avatars", model.AvatarName);
                        if (File.Exists(deletePath))
                        {
                            File.Delete(deletePath);
                        }
                    }

                    //Save New Image
                    user.UserAvatar = UniqCodeGenerator.GetAvatarName() + Path.GetExtension(model.UserAvatarFile.FileName);
                    string imagePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot/Images/Avatars", user.UserAvatar);
                    using (var stream = new FileStream(imagePath, FileMode.Create))
                    {
                        await model.UserAvatarFile.CopyToAsync(stream);
                    }
                }

                _db.Users.Update(user);
                _db.SaveChanges();
            }
            catch
            {

            }
        }

        public bool IsAdmin(int userId)
        {
            if (_db.UserRoles.Where(u => u.RoleId == 1 && u.UserId == userId) == null)
                return false;
            return true;
        }
    }
}
