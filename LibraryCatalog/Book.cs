using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryCatalog.Models
{
    public class Book
    {
        private string _isbn;
        private string _title;
        private string _author;
        private int _yearPublished;
        private int _copiesAvailable;

        public string ISBN
        { 
            get 
            { 
                return _isbn; 
            } 
            set 
            { 
                _isbn = value; 
            } 
        }

        public string Title 
        { 
            get 
            { 
                return _title; 
            } 
            set 
            { 
                _title = value; 
            } 
        }
        public string Author 
        { 
            get 
            { 
                return _author; 
            } 
            set 
            { 
                _author = value; 
            } 
        }

        public int YearPublished
        {
            get 
            { 
                return _yearPublished; 
            }
            set
            {
                int currentYear = DateTime.Now.Year;
                if (value < 1450 || value > currentYear) //[cite: 1]
                    _yearPublished = 1450; //[cite: 1]
                else
                    _yearPublished = value;
            }
        }

        public int CopiesAvailable
        {
            get 
            { 
                return _copiesAvailable; 
            }
            set
            {
                if (value < 0) //[cite: 1]
                    _copiesAvailable = 0; //[cite: 1]
                else
                    _copiesAvailable = value;
            }
        }

        public Book()
        {
            ISBN = "000-0000000000"; //[cite: 1]
            Title = "Untitled"; //[cite: 1]
            Author = "Unknown"; //[cite: 1]
            YearPublished = 1450; //[cite: 1]
            CopiesAvailable = 0; //[cite: 1]
        }

        public Book(string isbn, string title, string author) : this()
        {
            ISBN = isbn;
            Title = title;
            Author = author;
        }

        public Book(string isbn, string title, string author, int year, int copies)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            YearPublished = year; // Assignments route through properties to trigger validation[cite: 1]
            CopiesAvailable = copies;
        }

        public string GetDetails()
        {
            return $"Title: {Title}\r\nAuthor: {Author}\r\nISBN: {ISBN}\r\nYear Published: {YearPublished}\r\nCopies Available: {CopiesAvailable}";
        }

        public bool BorrowCopy()
        {
            if (CopiesAvailable > 0) //[cite: 1]
            {
                CopiesAvailable--; //[cite: 1]
                return true; //[cite: 1]
            }
            return false; //[cite: 1]
        }

        public bool ReturnCopy()
        {
            CopiesAvailable++; //[cite: 1]
            return true; //[cite: 1]
        }
    }
}
