using ConsoleApp1.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    public class BookTypes : BaseEntity
    {
        public string Name { get; set; }


        public List<Books> Books { get; set; }
    }
}
