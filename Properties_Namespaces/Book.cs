using System;
using System.Collections.Generic;
using System.Text;

namespace Properties_Namespaces
{
    public class Book
    {
        string name;
        string author;
        string genre;
        int publication_year;

        public Book(string name, string author, string genre, int publication_year)
        {
            this.name = name;
            this.author = author;
            this.genre = genre;
            this.publication_year = publication_year;
        }

        public string Name { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public int Publication_year { get; set; }


        public override string ToString()
        {
            return $"Name: {name}\nAuthor: {author}\nGenre: {genre}\nPublication year: {publication_year}";
        }



    }
}
