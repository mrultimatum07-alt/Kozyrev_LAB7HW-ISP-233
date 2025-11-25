namespace lab7dz
{
    class Book
    {
        string? Title;
        string? Author;
        int Year;
        bool IsAvailable;

        public Book()
        {
            Title = "Неизвестно";
            Author = "Неизвестен";
            Year = 0;
            IsAvailable = false;
        }
        public Book(string title, string author, int year, bool isAvailable)
        {
            Title = title;
            Author = author;
            Year = year;
            IsAvailable = isAvailable;
        }


        public void PrintInfo()
        {
            string nalich = "Нет";
            if (IsAvailable)
                nalich = "Да";
            Console.WriteLine($"Название: \"{Title}\", Автор: {Author}, Год: {Year}, Доступна: {nalich}");
        }

    }

}
