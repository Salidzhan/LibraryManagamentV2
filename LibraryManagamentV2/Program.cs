using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

// ======================= MODELS =======================

class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public string Genre { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
}

class Member
{
    public int Id { get; set; }
    public string Name { get; set; }
}

class Loan
{
    public int BookId { get; set; }
    public int MemberId { get; set; }
    public DateTime DueDate { get; set; }
}

class Reservation
{
    public int BookId { get; set; }
    public int MemberId { get; set; }
}

// ======================= REPOSITORY =======================

class Repository
{
    public List<Book> Books = new List<Book>();
    public List<Member> Members = new List<Member>();
    public List<Loan> Loans = new List<Loan>();
    public List<Reservation> Reservations = new List<Reservation>();

    private int bookId = 1;
    private int memberId = 1;

    public int NextBookId() => bookId++;
    public int NextMemberId() => memberId++;

    public void Save()
    {
        var data = JsonSerializer.Serialize(this);
        File.WriteAllText("data.json", data);
    }

    public void Load()
    {
        if (!File.Exists("data.json")) return;

        var data = File.ReadAllText("data.json");
        var loaded = JsonSerializer.Deserialize<Repository>(data);

        if (loaded != null)
        {
            Books = loaded.Books ?? new List<Book>();
            Members = loaded.Members ?? new List<Member>();
            Loans = loaded.Loans ?? new List<Loan>();
            Reservations = loaded.Reservations ?? new List<Reservation>();


            bookId = Books.Count > 0 ? Books.Max(x => x.Id) + 1 : 1;
            memberId = Members.Count > 0 ? Members.Max(x => x.Id) + 1 : 1;
        }
    }
}

// ======================= PROGRAM =======================

class Program
{
    static Repository repo = new Repository();

    static void Main()
    {
        repo.Load();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== LIBRARY SYSTEM =====");

            Console.WriteLine("1 Add Book");
            Console.WriteLine("2 Edit Book");
            Console.WriteLine("3 Delete Book");
            Console.WriteLine("4 Add Member");
            Console.WriteLine("5 Loan Book");
            Console.WriteLine("6 Return Book");
            Console.WriteLine("7 Search Book");
            Console.WriteLine("8 Reserve Book");
            Console.WriteLine("9 Cancel Reservation");
            Console.WriteLine("10 Check Availability");
            Console.WriteLine("11 Overdue Loans");
            Console.WriteLine("12 Most Read Books");
            Console.WriteLine("13 Member History");
            Console.WriteLine("14 Active Reservations");
            Console.WriteLine("15 Occupancy");
            Console.WriteLine("16 Authors");
            Console.WriteLine("17 Save");
            Console.WriteLine("18 Load");
            Console.WriteLine("19 List Books");
            Console.WriteLine("20 Exit");

            if (!int.TryParse(Console.ReadLine(), out int c))
                continue;

            switch (c)
            {
                case 1: AddBook(); break;
                case 2: EditBook(); break;
                case 3: DeleteBook(); break;
                case 4: AddMember(); break;
                case 5: LoanBook(); break;
                case 6: ReturnBook(); break;
                case 7: Search(); break;
                case 8: Reserve(); break;
                case 9: CancelReserve(); break;
                case 10: Availability(); break;
                case 11: Overdue(); break;
                case 12: MostRead(); break;
                case 13: History(); break;
                case 14: ActiveRes(); break;
                case 15: Occupancy(); break;
                case 16: Authors(); break;
                case 17: repo.Save(); break;
                case 18: repo.Load(); break;
                case 19: ListBooks(); break;
                case 20: return;
            }

            Console.WriteLine("\nPress key...");
            Console.ReadKey();
        }
    }

    // ======================= BOOKS =======================

    static void AddBook()
    {
        Console.Write("Title: ");
        string title = Console.ReadLine();

        Console.Write("Author: ");
        string author = Console.ReadLine();

        Console.Write("Genre: ");
        string genre = Console.ReadLine();

        Console.Write("Copies: ");
        if (!int.TryParse(Console.ReadLine(), out int copies) || copies <= 0)
        {
            Console.WriteLine("Invalid copies!");
            return;
        }

        repo.Books.Add(new Book
        {
            Id = repo.NextBookId(),
            Title = title,
            Author = author,
            Genre = genre,
            TotalCopies = copies,
            AvailableCopies = copies
        });
    }

    static void EditBook()
    {
        Console.Write("Book ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) return;

        var b = repo.Books.FirstOrDefault(x => x.Id == id);
        if (b == null) return;

        Console.Write("New Title: ");
        b.Title = Console.ReadLine();
    }

    static void DeleteBook()
    {
        Console.Write("Book ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) return;

        repo.Books.RemoveAll(x => x.Id == id);
    }

    static void ListBooks()
    {
        foreach (var b in repo.Books)
            Console.WriteLine($"{b.Id} {b.Title} ({b.AvailableCopies}/{b.TotalCopies})");
    }

    static void Search()
    {
        Console.Write("Search: ");
        string t = Console.ReadLine()?.ToLower();

        foreach (var b in repo.Books.Where(x => x.Title.ToLower().Contains(t)))
            Console.WriteLine(b.Title);
    }

    // ======================= MEMBERS =======================

    static void AddMember()
    {
        Console.Write("Name: ");
        string name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Invalid name!");
            return;
        }

        repo.Members.Add(new Member
        {
            Id = repo.NextMemberId(),
            Name = name
        });
    }

    // ======================= LOANS =======================

    static void LoanBook()
    {
        Console.Write("Book ID: ");
        if (!int.TryParse(Console.ReadLine(), out int bookId)) return;

        Console.Write("Member ID: ");
        if (!int.TryParse(Console.ReadLine(), out int memberId)) return;

        var b = repo.Books.FirstOrDefault(x => x.Id == bookId);
        var m = repo.Members.FirstOrDefault(x => x.Id == memberId);

        if (b == null || m == null)
        {
            Console.WriteLine("Invalid data!");
            return;
        }

        if (b.AvailableCopies <= 0)
        {
            Console.WriteLine("No copies!");
            return;
        }

        if (repo.Loans.Any(x => x.BookId == bookId && x.MemberId == memberId))
        {
            Console.WriteLine("Already borrowed!");
            return;
        }

        repo.Loans.Add(new Loan
        {
            BookId = bookId,
            MemberId = memberId,
            DueDate = DateTime.Now.AddDays(7)
        });

        b.AvailableCopies--;
    }

    static void ReturnBook()
    {
        Console.Write("Book ID: ");
        if (!int.TryParse(Console.ReadLine(), out int bookId)) return;

        Console.Write("Member ID: ");
        if (!int.TryParse(Console.ReadLine(), out int memberId)) return;

        var loan = repo.Loans.FirstOrDefault(x => x.BookId == bookId && x.MemberId == memberId);
        if (loan == null)
        {
            Console.WriteLine("Loan not found!");
            return;
        }

        repo.Loans.Remove(loan);

        var b = repo.Books.FirstOrDefault(x => x.Id == bookId);
        if (b != null) b.AvailableCopies++;
    }

    // ======================= RESERVATIONS =======================

    static void Reserve()
    {
        Console.Write("Book ID: ");
        if (!int.TryParse(Console.ReadLine(), out int bookId)) return;

        Console.Write("Member ID: ");
        if (!int.TryParse(Console.ReadLine(), out int memberId)) return;

        repo.Reservations.Add(new Reservation
        {
            BookId = bookId,
            MemberId = memberId
        });
    }

    static void CancelReserve()
    {
        Console.Write("Book ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) return;

        repo.Reservations.RemoveAll(x => x.BookId == id);
    }

    // ======================= REPORTS =======================

    static void Availability()
    {
        Console.Write("Book ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) return;

        var b = repo.Books.FirstOrDefault(x => x.Id == id);
        if (b != null)
            Console.WriteLine($"Available: {b.AvailableCopies}");
    }

    static void Overdue()
    {
        foreach (var l in repo.Loans)
        {
            if (DateTime.Now > l.DueDate)
                Console.WriteLine(l.BookId);
        }
    }

    static void MostRead()
    {
        foreach (var g in repo.Loans.GroupBy(x => x.BookId))
            Console.WriteLine($"{g.Key}: {g.Count()}");
    }

    static void History()
    {
        Console.Write("Member ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) return;

        foreach (var l in repo.Loans.Where(x => x.MemberId == id))
            Console.WriteLine(l.BookId);
    }

    static void ActiveRes()
    {
        foreach (var r in repo.Reservations)
            Console.WriteLine(r.BookId);
    }

    static void Occupancy()
    {
        int total = repo.Books.Sum(x => x.TotalCopies);
        int borrowed = repo.Loans.Count;

        if (total == 0)
        {
            Console.WriteLine("No books!");
            return;
        }

        Console.WriteLine($"Occupancy: {(double)borrowed / total * 100:F2}%");
    }

    static void Authors()
    {
        foreach (var a in repo.Books.Select(x => x.Author).Distinct())
            Console.WriteLine(a);
    }
}