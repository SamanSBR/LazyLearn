using LazyLearn.DataLayer.DataBase.DomainClasses;
using LazyLearn.DataLayer.DataTransferObjects;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LazyLearn.DataLayer.Services.InterFaces
{
    public interface IUserService
    {
        #region General
        bool IsExistUserName(string userName);
        bool IsExistEmail(string Email);
        int AddUser(User user);
        User GetUserByEmail(string email);
        public int GetUserIdByUserName(string userName);
        User LogInUser(LogInViewModel logInModel);
        User GetUserByActiveCode(string activeCode);
        bool ActiveUser(User user);
        SideBarUserPanelViewModel GetSideBarInformationById(int id);
        string GetUserNameById(int id);
        UserInformationViewModel GetUserInformationById(int id);
        User GetUserById(int id);
        bool ChangedPassWord(ChangePasswordViewModel viewModel);
        string GetActiveCodeByEmail(string email);
        Task ChangeUserAvatar(EditProfileViewModel model);
        #endregion

        #region Admin Panel
        bool IsAdmin(int userId);
        UserForAdminViewModel GetUsersForAdmin(int pageId = 1, string filterEmail = "", string filterUserName = "");
        public int AddUserFromAdmin(CreateUserViewModel user);
        public EditUserViewModel GetUserForShowInEditMode(int userId);
        public void EditUserFromAdmin(EditUserViewModel editUser);
        int DeleteUserById(int id);
        #endregion

        #region Wallet
        public int BalanceUserWallet(string userName);
        public int BalanceUserWallet(int userId);
        public List<WalletViewModel> GetWalletUser(string userName);

        public List<WalletViewModel> GetWalletUser(int userId);
        public int ChargeWallet(string userName, int amount, string description, bool isPay = false);
        public int ChargeWallet(int id, int amount, string description, bool isPay = false);
        public int AddWallet(Wallet wallet);
        public Wallet GetWalletByWalletId(int walletId);
        public void UpdateWallet(Wallet wallet);

        #endregion
    }
}
