using NET_LAB_6_BITS_241_Zaritskaya;
using System.Collections.Generic;

namespace NET_LAB_6_BITS_241_Zaritskaya
{
    public interface IPersonManager
    {
        void AddPerson(Person person);
        bool RemovePerson(Person person);
        Person FindPersonByName(string firstName, string lastName);
        List<Person> GetAllPeople();

        List<Person> FindByAge(int age);
        List<Person> FindByAgeRange(int minAge, int maxAge);
        List<Person> FindByLastName(string lastName);

        void SortByLastName();
        void SortByAge();
        void SortByFirstName();

        int GetTotalCount();
        double GetAverageAge();
        Person GetOldestPerson();
        Person GetYoungestPerson();

        void ClearAll();
        bool ContainsPerson(Person person);
        void UpdatePersonEmail(string firstName, string lastName, string newEmail);
    }
}
