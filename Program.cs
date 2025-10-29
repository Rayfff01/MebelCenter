using Mebel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mebel
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Создание новой учетной записи для пользователя\n");

            Console.Write("Введите логин пользователя: ");
            string login = Console.ReadLine();

            Console.Write("Введите пароль пользователя: ");
            string password = Console.ReadLine();

            Users newUser = new Users
            {
                Login = login,
                Password = password
            };

            Helper dbHelper = new Helper();

            try
            {
                dbHelper.CreateUser(newUser);

                Console.WriteLine($"\nЛогин пользователя: {newUser.Login}");
                Console.WriteLine($"Хешированный пароль пользователя: {newUser.Password}");
                Console.WriteLine("Учетная запись добавлена");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка при добавлении пользователя. Проверьте: {ex.Message}");
            }

            Console.ReadKey();
        }
    }
    
}
