using ConsoleApp1.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    public class Students : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int SchoolNumber { get; set; }
        public Enum Gender { get; set; }
        public DateTime BirthDay { get; set; }
        public string PhoneNumber { get; set; }



        public List <Books> Books { get; set; }


    }
}

