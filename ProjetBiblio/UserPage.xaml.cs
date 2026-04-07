using Newtonsoft.Json;
using System.Diagnostics;

namespace ProjetBiblio;

public partial class UserPage : ContentPage
{
	User user;
	public UserPage()
	{
		InitializeComponent();
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadUser();
    }

	public async Task LoadUser() {
        if (ConnectionHandler.Instance.IsConnected)
        {
            user = ConnectionHandler.Instance.CurrentUser;
        }
        else
        {
            await Navigation.PopToRootAsync();
        }

        view_user.BindingContext = user;
    }
}