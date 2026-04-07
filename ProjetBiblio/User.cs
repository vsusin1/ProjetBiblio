namespace ProjetBiblio
{
    public class User
    {
        private int id;
        private string login;
        private string username;
        private string password;
        private string profileImage;

        public int Id
        {
            get => id; set => id = value;
        }
        public string Login
        {
            get => login; set => login = value;
        }

        public string Username
        {
            get => username; set => username = value;
        }

        public string Password
        {
            get => password; set => password = value;
        }

        public string ProfileImage
        {
            get => profileImage; set => profileImage = value;
        }

        public override string ToString()
        {
            return $"[User {id}]\n" +
                $"- Login: {login}\n" +
                $"- Username: {username}\n" +
                $"- Password: {password}\n" +
                $"- ProfileImage: {profileImage}\n\n";
        }

        public User(int id, string login, string username, string password, string profileImage)
        {
            this.id = id;
            this.login = login;
            this.username = username;
            this.password = password;
            this.profileImage = profileImage;
        }
    }
}
