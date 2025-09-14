using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
namespace Database
{
    public class ReadCS
    {
        public static string ASPDB
        {
            get {return ConfigurationManager.ConnectionStrings["ASPDBCS"].ConnectionString;}
            //get {return ConfigurationManager.ConnectionStrings["mohit"].ConnectionString;}
            //get {return ConfigurationManager.ConnectionStrings["masterDB"].ConnectionString;}
        }
    }
}