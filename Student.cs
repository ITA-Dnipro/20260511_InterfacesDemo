using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260511_InterfacesDemo
{
    public class Student: IComparable<Student>
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public double AverageGrade { get; set; }
    
        public Student(string name, int age, double averageGrade)
        {
            Name = name;
            Age = age;
            AverageGrade = averageGrade;
        }

        public int CompareTo(Student other)
        {
            if (other == null) return 1;

            // Compare by AverageGrade
            int result = AverageGrade.CompareTo(other.AverageGrade);
            if (result == 0)
            {
                // If equal, compare by Age
                result = Age.CompareTo(other.Age);
                if (result == 0)
                {
                    // If still equal, compare by Name
                    result = Name.CompareTo(other.Name);
                }
            }

            //return result;

            return result * -1;
        }

        public override string ToString()
        {
            return $"{Name}, Age: {Age}, Average Grade: {AverageGrade}";
        }
    }
}
