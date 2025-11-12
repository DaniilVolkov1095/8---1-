using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _8_ПР___1_версия
{
    //internal interface Interface1
    //{
    //}
    interface IPerson
    {
        string FullName { get; set; }
        string Gender { get; set; }
        int YearOfBith { get; set; }
        string PlaseOfBirth { get; set; }
        string Nationality { get; set; }

        string ShowInfo();
    }
}
