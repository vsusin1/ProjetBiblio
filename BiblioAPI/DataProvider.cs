namespace BiblioAPI
{
    public class DataProvider
    {
        /// <summary>
        /// Retourne la liste de tous les livres disponibles.
        /// </summary>
        public static List<Book> Books = new List<Book>()
        {
            new Book("Ils étaient dix", "Agatha Christie", "", 8, "ils_etaient_dix.jpg", 1),
            new Book("Le Petit Robert : édition 2026", "Le Petit Robert", "Un dictionnaire du français", 65, "petit_robert.jpg", 2),
            new Book("Boyfriends: Tome 7", "Quelqu'un", "", 9, "", 3),
            new Book("Le Seigneur des Anneaux tome 1: La communauté de l'Anneau", "J. R. R. Tolkien", "Une histoire de hobbits, de nains, d'elfes et d'orcs.", 14, "lotr_1.jpg", 4),
            new Book("Gatsby le Magnifique", "F. Scott Fitzgerald", "Un roman à propos de la décadente Amérique du début du siècle dernier.", 10, "https://example.com/great-gatsby.jpg", 7),
            new Book("1984", "George Orwell", "Un roman dystopique sur la surveillance de masse.", 15, "orwell_1984.jpg", 5),
            new Book("Fahrenheit 451", "Ray Bradbury", "Un roman dystopique à propos d'une société future dans laquelle les livres sont interdits, et des 'pompiers' brûlent tous ceux qu'ils trouvent.", 8, "fahrenheit451.png", 5),
            new Book("The Legend of Zelda: Souvenirs d'enfance", "Matthieu Meriot", "Matthieu Meriot raconte ses souvenirs d'enfance.", 147, "", 9),
            new Book("Guerre et Paix: Tome 1", "Léon Tolstoy", "", 10, "guerrepaix.jpg", 10),
            new Book("Guerre et Paix: Tome 587", "Léon Tolstoy", "", 10, "guerrepaix.jpg", 10),
            new Book("L'archipel du Goulag", "Alexandre Soljenitsyne", "", 14, "goulag.webp", 10),
            new Book("Merci pour ce moment", "Valérie Trierweiler", "", 142, "", 9),
            new Book("Fondation: tome 1", "Isaac Asimov", "", 12, "fondation.webp", 5),
            new Book("Ravage", "René Barjavel", "", 9, "ravage.webp", 5),
            new Book("La nuit des temps", "René Barjavel", "", 9, "nuit_des_temps.jpg", 5)

        };

        static List<Category> _categories = new List<Category>()
        {
            new Category(1, "Roman policier", "Détectives, crimes, etc...", "https://cdn-icons-png.flaticon.com/512/1828/1828884.png"),
            new Category(2, "Encyclopédies", "", "https://cdn-icons-png.flaticon.com/512/1828/1828884.png"),
            new Category(3, "Romance", "", "https://cdn-icons-png.flaticon.com/512/1828/1828884.png"),
            new Category(4, "Fantasy", "", "https://cdn-icons-png.flaticon.com/512/1828/1828884.png"),
            new Category(5, "Sci-fi", "", "https://cdn-icons-png.flaticon.com/512/1828/1828884.png"),
            new Category(6, "Aventure", "", "https://cdn-icons-png.flaticon.com/512/1828/1828884.png"),
            new Category(7, "Romans", "", "https://cdn-icons-png.flaticon.com/512/1828/1828884.png"),
            new Category(8, "Romantasy", "", "https://cdn-icons-png.flaticon.com/512/1828/1828884.png"),
            new Category(9, "Biographie", "", "https://cdn-icons-png.flaticon.com/512/1828/1828884.png"),
            new Category(10, "Roman historique", "", "https://cdn-icons-png.flaticon.com/512/1828/1828884.png"),
            new Category(11, "Roman d'anticipation", "", "https://cdn-icons-png.flaticon.com/512/1828/1828884.png")
        };


        /// <summary>
        /// Retourne toutes les catégories de livres.
        /// </summary>
        public static List<Category> Categories
        {
            get
            {
                foreach (var cat in _categories)
                {
                    cat.Count = Books.Where(b => b.CategoryId == cat.Id).Count();
                }

                return _categories;
            }
        }
    }
}
