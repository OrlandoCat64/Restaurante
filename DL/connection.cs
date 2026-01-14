using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL
{
    public class connection
    {

        public static string GetConnection()
        {
            string conexion = ConfigurationManager.ConnectionStrings["Restaurante"].ToString();
            return conexion;
        }
    }
}
