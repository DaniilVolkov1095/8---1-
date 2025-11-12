using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _8_ПР___1_версия
{
    struct Person : IPerson
    {
        public string FullName { get; set; }
        public string Gender { get; set; }
        public int yearofbitrh;
        public int YearOfBith
        {
            get { return yearofbitrh; }
            set
            {
                if (value >= 1910 && value<= DateTime.Now.Year)
                {
                    yearofbitrh = value;
                }
                else
                {
                    throw new ArgumentException("Дата рождения доступна с 1910 года по действующий на данным момент год ");
                }
            }
        }
        public string PlaseOfBirth { get; set; }
        public string Nationality { get; set; }

        
        public Person(string newfullname, string newgender, int newyearofbirth, string newplaceofbirth, string newnationatity)
        {
            FullName = newfullname;
            Gender = newgender;
            YearOfBith = newyearofbirth;
            PlaseOfBirth = newplaceofbirth;
            Nationality = newnationatity;
        }
        // Метод для вычисления возраста человека
        public int CalculateAge()
        {
            return DateTime.Now.Year - yearofbitrh;
        }
        public string ShowInfo()
        {
            return $" ФИО: {FullName}, пол: {Gender}, год рождения: {YearOfBith}, место рождения: {PlaseOfBirth} и национальность: {Nationality}";
        }

    }
}
