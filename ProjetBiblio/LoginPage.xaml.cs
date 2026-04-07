
namespace ProjetBiblio;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}

    /// <summary>
    /// Se déclenche lorsqu'on clique sur le bouton de connexion.
    /// <br/>
    /// Récupère les valeurs du login et du mot de passe, vérifie qu'ils ne sont pas vides,
	/// <br/>
	/// puis tente de se connecter via le ConnectionHandler.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private async void LoginButton_Clicked(object sender, EventArgs e)
	{
		string username = entryUsername.Text;
		string password = entryPassword.Text;

		int checkCount = 0;

		if (password != null && password.Length > 0)
			checkCount++;

		if (username != null && username.Length > 0)
			checkCount++;

		User user = null;
		if (checkCount >= 2)
		{
			await ConnectionHandler.Instance.TryLogin(username, password);

			user = ConnectionHandler.Instance.CurrentUser;

			if (user != null)
			{
				await Navigation.PushAsync(new MainPage());
			}
		}


	}
}