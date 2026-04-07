namespace ProjetBiblio
{
    public class Category
    {
        private int id;
        private string title;
        private string description;
        private int count;
        private string image;
        
        public int Id { get => id; set => id = value; }
        public string Title { get => title; set => title = value; }
        public string Description { get => description; set => description = value; }
        public int Count { get => count; set => count = value; }
        public string Image { get => image; set => image = value; }

        public string CountString { get => $"{count} réferences";  }

        public Category(int id, string title, int count, string description, string image)
        {
            this.Id = id;
            this.Title = title;
            this.Description = description;
            this.Count = count;
            this.Image = image;
        }
    }
}
