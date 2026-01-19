namespace Lesson_12._1._5
{
    public class User
    {
        public User(string login, string name, bool isPremium) 
        {
            Login = login;
            Name = name;
            IsPremium = isPremium;
        }
        public string Login { get; set; }
        public string Name { get; set; }
        public bool IsPremium { get; set; }
    }
}
