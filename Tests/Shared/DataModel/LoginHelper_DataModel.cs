namespace TrueMedLIS.Tests.Shared.DataModel
{
    public class LoginHelper_DataModel
    {
        public LoginPageWrapper LoginPage { get; set; } = null!;

        public class LoginPageWrapper
        {
            public LoginPageLocators Locators { get; set; } = null!;
            public LoginPageUrls PageUrls { get; set; } = null!;
            public LoginPageAPIUrls APIUrls { get; set; } = null!;
        }

        public class LoginPageLocators
        {
            public string Username { get; set; } = null!;
            public string Password { get; set; } = null!;
            public string SignInButton { get; set; } = null!;
            public string MyFavoriteMenuHeaderText { get; set; } = null!;
        }

        public class LoginPageUrls
        {
            public string LoginPage { get; set; } = null!;
            public string MyFavoritesPage { get; set; } = null!;
        }

        public class LoginPageAPIUrls
        {
            public string TokenAPI { get; set; } = null!;
            public string GetUserFavouriteMenuAPI { get; set; } = null!;
            public string GetLogoV2API { get; set; } = null!;

        }

        public class LoginAsCustomRoleAsync : APIAndUIValidationResultDataModel
        {
            public TimeSpan? TestDuration { get; set; }
            public List<int>? ListOfResponseCodesOnLoginEvent { get; set; }
            public bool IsSuccessfulRedirectionToAfterLogin { get; set; }
        }
    }
}
