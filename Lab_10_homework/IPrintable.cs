using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_10_homework
{
    public interface IPrintable
    {
        void PrintInfo();
    }
        public class Book : IPrintable
        {
            public string Title { get; set; }
            public string Author { get; set; }
            public int Year { get; set; }

            public Book(string title, string author, int year)
            {
                Title = title;
                Author = author;
                Year = year;
            }

            public void PrintInfo()
            {
                Console.WriteLine($"Название  книги: {Title}\n Автор книги: {Author}\n Год создания: {Year}");
            }

        }

        public class Magazine : IPrintable
        {
            public string Name { get; set; }
            public string Publisher { get; set; }


            public Magazine(string name, string publisher)
            {
                Name = name;
                Publisher = publisher;
            }
            public void PrintInfo()
            {
                Console.WriteLine($"Название  магазина: {Name}\n Название издания:: {Publisher}");
            }

        }

    
}
