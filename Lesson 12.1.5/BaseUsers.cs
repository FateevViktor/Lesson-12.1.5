namespace Lesson_12._1._5
{
    public class BaseUsers
    {
        public User[] users = new User[5];
        public BaseUsers()
        {
            //Первый пользователь
            users[0] = new User("Petrovich", "Petr", true);

            //Второй пользователь
            users[1] = new User("FVV", "Viktor", false);

            //Третий пользователь
            users[2] = new User("Gaika", "Galina", true);

            //Четвертый пользователь
            users[3] = new User("Neznaika", "Maxim", false);

            //Пятый пользователь
            users[4] = new User("Vladimir82", "Vladimir", false);
        }   
    }
}
