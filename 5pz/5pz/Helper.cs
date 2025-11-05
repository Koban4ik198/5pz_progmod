using _5pz.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5pz
{
    internal class Helper
    {
        private static RestaurantEntities context;
        public static RestaurantEntities GetContext()
        {
            if (context == null)
            {
                context = new RestaurantEntities();
            }
            return context;
        }

        public static void CreateClient(Clients client)
        {
            context.Clients.Add(client);
            context.SaveChanges();
        }

        public static void CreateAutho(UserAuthorization autho)
        {
            context.UserAuthorization.Add(autho);
            context.SaveChanges();

        }

        public static void CreateEmployee(Employees employees)
        {
            context.Employees.Add(employees);
            context.SaveChanges();
        }
    }
}
