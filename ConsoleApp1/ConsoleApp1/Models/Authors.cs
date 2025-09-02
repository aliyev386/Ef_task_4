using ConsoleApp1.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    public class Authors : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }


        public List<Books> books { get; set; }

    }
}
