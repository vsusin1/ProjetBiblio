
using Newtonsoft.Json;
using System.Diagnostics;
using System.Text.Json.Serialization;

namespace ProjetBiblio
{
    public partial class MainPage : ContentPage
    {
        List<Category> categories;

        public MainPage()
        {
            InitializeComponent();

            categories = new List<Category>();
            Title = "Catégories";
        }

        /// <summary>
        /// Se déclenche lorsque la page apparaît à l'écran. Charge les catégories depuis l'API et les affiche dans la ListView.
        /// </summary>
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadDataFromAPI();
        }

        /// <summary>
        /// Obtient les catégories de l'API et les affiche dans la ListView.
        /// </summary>
        /// <returns></returns>
        public async Task LoadDataFromAPI()
        {
            categories = await Helper.GetHttp<List<Category>>("http://localhost:5227/api/categories/");

            view_categories.ItemsSource = categories;
        }

        /// <summary>
        /// Se déclenche lorsque l'utilisateur clique sur l'icône de profil dans la barre d'outils.
        /// <br/>Si l'utilisateur est connecté, il navigue vers la page de profil.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void ToolbarItem_Clicked(object sender, EventArgs e)
        {
            if (ConnectionHandler.Instance.IsConnected)
                await Navigation.PushAsync(new UserPage());
        }

        /// <summary>
        /// Se déclenche lorsque l'utilisateur sélectionne une catégorie dans la ListView.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void ViewCategories_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Category selected = (Category)view_categories.SelectedItem;

            //await DisplayAlertAsync("Info", $"Selected ID: {selected.Id}", "OK");

            await Navigation.PushAsync(new LivrePage(selected.Id));
        }
    }
}
