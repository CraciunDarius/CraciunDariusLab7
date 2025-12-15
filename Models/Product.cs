using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using System.ComponentModel.DataAnnotations;
namespace CraciunDariusLab7.Models
{
    public class Product
    {
        
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        [SQLite.MaxLength(255)]
        public string Description { get; set; }

        [OneToMany]
        public List<ListProduct> ListProducts { get; set; }
    }
}
