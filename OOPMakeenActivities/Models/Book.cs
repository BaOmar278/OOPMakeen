using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenActivities.Models
{
    internal class Book
    {
        public string title { get; set; }
        public string author { get; set; }
        public int year { get; set; }
        public string isbn { get; set; }

        public Book(string title, string author, int year, string isbn)
        {
            this.title = title;
            this.author = author;
            this.year = year;
            this.isbn = isbn;
        }

        public void PrintBookInfo()
        {
            Console.WriteLine($"Title: {title}, Author: {author}, Year: {year}, ISBN: {isbn}");
        }

        public bool isOlderThan(int year)
        {
            return this.year < year;
        }
    }
}
