using System;
using System.Web;
using System.Web.Security;
using myasp.DAL;
using myasp.Models;

namespace myasp.Services
{
    public static class UserSession
    {
        public const string DefaultAvatar = "images/avatar-default.gif";

        public static void SignIn(UserInfo user, bool rememberMe)
        {
            FillSession(user);
            FormsAuthentication.SetAuthCookie(user.Id.ToString(), rememberMe);
        }

        public static void FillSession(UserInfo user)
        {
            HttpContext.Current.Session["UserId"] = user.Id;
            HttpContext.Current.Session["Account"] = user.Account;
            HttpContext.Current.Session["ImageUrl"] = NormalizeAvatar(user.ImageUrl);
            HttpContext.Current.Session["LoginCount"] = user.LoginCount;
            HttpContext.Current.Session["Manager"] = user.Manager;
        }

        public static UserInfo GetApprovedCurrentUser()
        {
            var context = HttpContext.Current;
            if (context == null || !context.Request.IsAuthenticated || context.User == null || context.User.Identity == null)
            {
                return null;
            }

            int userId;
            if (!int.TryParse(context.User.Identity.Name, out userId))
            {
                SignOut();
                return null;
            }

            UserInfo user = new UserRepository().GetUserById(userId);
            if (user == null || !user.IsApproved)
            {
                SignOut();
                return null;
            }

            FillSession(user);
            return user;
        }

        public static void SignOut()
        {
            FormsAuthentication.SignOut();
            if (HttpContext.Current != null)
            {
                HttpContext.Current.Session.Clear();
            }
        }

        public static string NormalizeAvatar(string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                return DefaultAvatar;
            }

            string value = imageUrl.Trim().Replace('\\', '/');
            return value.StartsWith("/") ? value.TrimStart('/') : value;
        }
    }
}
