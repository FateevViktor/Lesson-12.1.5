namespace Lesson_12._1._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BaseUsers baseUsers = new();

            /// Поприветствуем всех пользователей
            foreach (var user in baseUsers.users)
            {
                Console.WriteLine("Здравствуйте " + user.Name + ", вы зарегистрированы под логином " + user.Login + "\n");
                if (user.IsPremium == false)
                {
                    Console.WriteLine("Вам необходимо посмотреть рекламу");
                    ShowAds();
                }
            }
        }
        /// <summary>
        /// Показ рекламы
        /// </summary>
        static void ShowAds()
        {
            Console.WriteLine("Посетите наш новый сайт с бесплатными играми free.games.for.a.fool.com");
            // Остановка на 1 с
            Thread.Sleep(1000);

            Console.WriteLine("Купите подписку на МыКомбо и слушайте музыку везде и всегда.");
            // Остановка на 2 с
            Thread.Sleep(2000);

            Console.WriteLine("Оформите премиум-подписку на наш сервис, чтобы не видеть рекламу. \n");
            // Остановка на 3 с
            Thread.Sleep(3000);
        }
    }
}
