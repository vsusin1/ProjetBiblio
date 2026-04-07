using Newtonsoft.Json;
namespace ProjetBiblio;

public partial class LivrePage : ContentPage
{

	private int categoryId = -1;

	private List<Book> books;
    private Category category;
	public LivrePage(int catId)
	{
		InitializeComponent();
		categoryId = catId;

        books = new List<Book>();

	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadBooksFromAPI();
        await LoadCategory();
    }
    
    public async Task LoadCategory()
    {
        string url = $"http://localhost:5227/api/categories/{categoryId}";

        if (categoryId > -1)
        {

            category = await Helper.GetHttp<Category>(url);

            Title = $"Livres de la catégorie {category.Title}";
        }
        else
        {
            
            Title = $"Tous les livres";
        }
    }

    public async Task LoadBooksFromAPI()
    {
        List<Book> allBooks = await Helper.GetHttp<List<Book>>("http://localhost:5227/api/books/");
        //await DisplayAlertAsync("Info", "Loading books", "ok");
        if (allBooks != null)
        {
            books = allBooks.Where(x => x.CategoryId == categoryId).ToList();

        }

        label_categorie_vide.IsVisible = (books.Count == 0);

        view_books.ItemsSource = books;
    }
}