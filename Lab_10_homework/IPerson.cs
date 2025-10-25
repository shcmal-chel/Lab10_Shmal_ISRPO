using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_10_homework
{
    internal interface IPerson
    {
        string GetInfo();
    }

    class Student : IPerson
    {
        public string Name { get; set; }
        public int Age { get; set; }


        public Student(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public string GetInfo()
        {
            return $"Имя студента: {Name}\nВозраст студента: {Age}";
        }

    }

     class Teacher : IPerson
    {
        public string Name { get; set; }
        public string Subject { get; set; }

        public Teacher(string name, string subject)
        {
            Name = name;
            Subject = subject;
        }

        public string GetInfo()
        {
            return $"Имя учителя: {Name}\nКафедра учителя: {Subject}";
        }

    }
}