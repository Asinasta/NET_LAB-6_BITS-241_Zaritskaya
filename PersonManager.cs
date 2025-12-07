using NET_LAB_6_BITS_241_Zaritskaya;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NET_LAB_6_BITS_241_Zaritskaya
{
    public class PersonManager : IPersonManager
    {
        private List<Person> _people;

        public PersonManager()
        {
            _people = new List<Person>();
        }

        public PersonManager(List<Person> initialList)
        {
            _people = new List<Person>(initialList);
        }

        public void AddPerson(Person person)
        {
            if (person == null)
                throw new ArgumentNullException(nameof(person));

            _people.Add(person);
        }

        public bool RemovePerson(Person person)
        {
            if (person == null)
                return false;

            return _people.Remove(person);
        }

        public Person FindPersonByName(string firstName, string lastName)
        {
            return _people.FirstOrDefault(p =>
                p.FirstName.Equals(firstName, StringComparison.OrdinalIgnoreCase) &&
                p.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase));
        }

        public List<Person> GetAllPeople()
        {
            return new List<Person>(_people);
        }

        public List<Person> FindByAge(int age)
        {
            return _people.Where(p => p.Age == age).ToList();
        }

        public List<Person> FindByAgeRange(int minAge, int maxAge)
        {
            return _people.Where(p => p.Age >= minAge && p.Age <= maxAge).ToList();
        }

        public List<Person> FindByLastName(string lastName)
        {
            return _people.Where(p =>
                p.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public void SortByLastName()
        {
            _people.Sort();
        }

        public void SortByAge()
        {
            _people = _people.OrderBy(p => p.Age).ToList();
        }

        public void SortByFirstName()
        {
            _people = _people.OrderBy(p => p.FirstName).ToList();
        }

        public int GetTotalCount()
        {
            return _people.Count;
        }

        public double GetAverageAge()
        {
            if (_people.Count == 0)
                return 0;

            return _people.Average(p => p.Age);
        }

        public Person GetOldestPerson()
        {
            return _people.OrderByDescending(p => p.Age).FirstOrDefault();
        }

        public Person GetYoungestPerson()
        {
            return _people.OrderBy(p => p.Age).FirstOrDefault();
        }

        public void ClearAll()
        {
            _people.Clear();
        }

        public bool ContainsPerson(Person person)
        {
            return _people.Contains(person);
        }

        public void UpdatePersonEmail(string firstName, string lastName, string newEmail)
        {
            var person = FindPersonByName(firstName, lastName);
            if (person != null)
            {
                person.Email = newEmail;
            }
        }
    }
}
