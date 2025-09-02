using ConsoleApp1.Models.Base;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    public class Books : BaseEntity
    {
        public string Name { get; set; }
        public int PageCount { get; set; }


        public List<Students> Students { get; set; }

        public Authors authors { get; set; }

        public BookTypes BookTypes { get; set; }


    }
}
