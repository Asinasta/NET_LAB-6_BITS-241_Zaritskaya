using System;

namespace NET_LAB_6_BITS_241_Zaritskaya
{
    public class Person : IComparable<Person>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }

        public Person(string firstName, string lastName, int age, string email)
        {
            FirstName = firstName;
            LastName = lastName;
            Age = age;
            Email = email;
        }

        public override string ToString()
        {
            return $"Фамилия: {FirstName}, Имя: {LastName}, Возраст: {Age} лет, Почта: {Email}";
        }

        public int CompareTo(Person other)
        {
            return LastName.CompareTo(other.LastName);
        }

        public override bool Equals(object obj)
        {
            if (obj is Person other)
            {
                return FirstName == other.FirstName &&
                       LastName == other.LastName &&
                       Age == other.Age &&
                       Email == other.Email;
            }
            return false;
        }

        public override int GetHashCode()
        {

            return (FirstName + LastName + Age + Email).GetHashCode();
        }
    }
}
