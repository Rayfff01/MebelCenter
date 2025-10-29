using Mebel.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HashPasswords;

namespace Mebel
{
    public class Helper
    {
        private static mebelEntities1 _context;

        /// <summary>
        /// Метод для получения контекста данных, необходимого для подключения к базе данных.
        /// </summary>
        /// <returns>Контекст данных типа mebelEntities.</returns>
        public static mebelEntities1 GetContext()
        {
            if (_context == null)
            {
                _context = new mebelEntities1();
            }
            return _context;
        }

        
        public void CreateUser(Users user)
        {
            mebelEntities1 currentContext = GetContext(); 

            Hash passwordHasher = new Hash();

            if (!string.IsNullOrEmpty(user.Password))
            {
                user.Password = passwordHasher.GetHash(user.Password);
            }

            currentContext.Users.Add(user);
            currentContext.SaveChanges();
        }

        
        public void UpdateUser(Users user)
        {
            mebelEntities1 currentContext = GetContext();

            currentContext.Entry(user).State = EntityState.Modified;
            currentContext.SaveChanges();
        }

        
        public void RemoveUser(int idUser)
        {
            var user = _context.Users.Find(idUser);
            _context.Users.Remove(user);
            _context.SaveChanges();
        }
       
        public List<Users> FiltrUsers()
        {
            return _context.Users.Where(x => x.Login.StartsWith("M") || x.Login.StartsWith("A")).ToList();
        }

        public List<Users> SortUsers()
        {
            return _context.Users.OrderBy(x => x.Login).ToList();
        }     
        
    }
}
