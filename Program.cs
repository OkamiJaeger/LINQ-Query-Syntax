namespace LINQ_Query_Syntax
{
    internal class Program
    {
        class famousPeople
        {
            public string Name { get; set; }
            public int? BirthYear { get; set; } = null;
            public int? DeathYear { get; set; } = null;
        }
        static void Main(string[] args)
        {
            IList<famousPeople> stemPeople = new List<famousPeople>() {
                new famousPeople() { Name= "Michael Faraday", BirthYear=1791,DeathYear=1867 },
                new famousPeople() { Name= "James Clerk Maxwell", BirthYear=1831,DeathYear=1879 },
                new famousPeople() { Name= "Marie Skłodowska Curie", BirthYear=1867,DeathYear=1934 },
                new famousPeople() { Name= "Katherine Johnson", BirthYear=1918,DeathYear=2020 },
                new famousPeople() { Name= "Jane C. Wright", BirthYear=1919,DeathYear=2013 },
                new famousPeople() { Name = "Tu YouYou", BirthYear= 1930 },
                new famousPeople() { Name = "Françoise Barré-Sinoussi", BirthYear=1947 },
                new famousPeople() {Name = "Lydia Villa-Komaroff", BirthYear=1947},
                new famousPeople() {Name = "Mae C. Jemison", BirthYear=1956},
                new famousPeople() {Name = "Stephen Hawking", BirthYear=1942,DeathYear=2018 },
                new famousPeople() {Name = "Tim Berners-Lee", BirthYear=1955 },
                new famousPeople() {Name = "Terence Tao", BirthYear=1975 },
                new famousPeople() {Name = "Florence Nightingale", BirthYear=1820,DeathYear=1910 },
                new famousPeople() {Name = "George Washington Carver", DeathYear=1943 },
                new famousPeople() {Name = "Frances Allen", BirthYear=1932,DeathYear=2020 },
                new famousPeople() {Name = "Bill Gates", BirthYear=1955 }
            };
            // Birthdays after 1900
            var Birth1900 = from People in stemPeople
                            where People.BirthYear >= 1900
                            select People;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("People born after 1900:");
            Console.ResetColor();
            foreach (var People in Birth1900)
            {
                Console.WriteLine($"{People.Name}: {People.BirthYear}");
            }

            // Names with two lower l
            var Name2l = from People in stemPeople
                         where People.Name.Count(c => c == 'l') == 2
                         select People;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("People with two l's:");
            Console.ResetColor();
            foreach (var People in Name2l)
            {
                Console.WriteLine($"{People.Name}");
            }

            // Count birthdays after 1950
            var CountBirth1950 = from People in stemPeople
                            where People.BirthYear >= 1950
                            select People;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Count of people born after 1950: {CountBirth1950.Count()}");
            Console.ResetColor();
            foreach (var People in CountBirth1950)
            {
                Console.WriteLine($"{People.Name}: {People.BirthYear}");
            }

            // Birthdays between 1920 and 2000, with names and count
            var Birth1920bet2000 = from People in stemPeople
                                 where People.BirthYear >= 1920 && People.BirthYear <= 2000
                                   select People;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Count of people born after between 1920 & 2000: {Birth1920bet2000.Count()}");
            Console.ResetColor();
            foreach (var People in Birth1920bet2000)
            {
                Console.WriteLine($"{People.Name}: {People.BirthYear}");
            }

            //sort list by year
            var SortYear = from People in stemPeople
                           orderby People.BirthYear ascending
                           select People;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Sorting list by birth year: ");
            Console.ResetColor();
            foreach (var People in SortYear)
            {
                Console.WriteLine($"{People.Name}: {People.BirthYear}");
            }

            //death year between 1960 and 2015, sort by name.
            var SortDeathName = from People in stemPeople
                            where People.DeathYear >= 1960 && People.DeathYear <= 2015
                            orderby People.Name ascending
                            select People;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"People with deaths between 1920 and 2015, Names sorted: ");
            Console.ResetColor();
            foreach (var People in SortDeathName)
            {
                Console.WriteLine($"{People.Name}: {People.DeathYear}");
            }
        }
    }
}
