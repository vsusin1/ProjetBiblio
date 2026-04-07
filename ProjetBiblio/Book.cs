using System.Runtime.InteropServices;

namespace ProjetBiblio
{
    public class Book
    {
        string title;
        string author;
        string summary;
        int price;
        string image;
        int categoryId;

        public string Title { get => title; set => title = value; }
        public string Author { get => author; set => author = value; }

        public string Summary { get => summary; set => summary = value;  }
        
        public int  Price { get => price; set => price = value; }
        public string Image { get => image; set => image = value; }
    
        public int CategoryId { get => categoryId; set => categoryId = value; }

        public string PriceString { get => $"{price} €"; }

        public Book(string title, string author, string summary, int price, string image, int categoryId)
        {
            this.Title = title;
            this.Author = author;
            this.Summary = summary;
            this.Price = price;
            this.Image = image;
            this.CategoryId = categoryId;
        }
    }
}
