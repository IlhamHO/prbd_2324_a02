using prbd_2324_a02.Model;
using System;
using PRBD_Framework;

namespace prbd_2324_a02.ViewModel
{
    public abstract class ViewModelCommon : ViewModelBase<User,PridContext>
    {
        public static bool IsAdmin => App.IsLoggedIn && App.CurrentUser is Administrator;

        public static bool IsNotAdmin => !IsAdmin;
    }
}
