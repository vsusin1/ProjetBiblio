namespace BiblioAPI
{
    public class Category
    {
        private int id;
        private string title;
        private string description;
        private string image;
        private int count;
        
        public int Id { get => id; set => id = value; }
        public string Title { get => title; set => title = value; }
        public string Description { get => description; set => description = value; }
        
        public string Image { get => image; set => image = value; }

        public int Count { get => count; set => count = value;  }

        public Category(int id, string title, string description, string image)
        {
            this.Id = id;
            this.Title = title;
            this.Description = description;
            this.Image = image;
        }
    }
}
