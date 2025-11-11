using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppBiblioteca
{
    public static class DatabaseConnection
    {
        public static string GetConnectionString()
        {
            string connectionString;
            string machineName = Environment.MachineName;

            if (machineName == "VITINHOPC")
            {
                connectionString = @"Data Source=VITINHOPC\SQLEXPRESS; Initial Catalog=BIBLIOTECADS; Integrated Security=True";
            }
            /*else if (machineName == "Lab3-11")
            {
                connectionString = @"Data Source=Lab3-11; Initial Catalog=BIBLIOTECADS; Integrated Security=True";
            }*/
            else
            {
                // Caso seja um outro computador, você pode definir uma conexão padrão
                connectionString = @"Data Source="+ machineName +"; Initial Catalog=BIBLIOTECADS; Integrated Security=True";
            }

            return connectionString;
        }
    }

}
