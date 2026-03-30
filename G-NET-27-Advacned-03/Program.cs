#region Exercise 1: Student Grade Manager
//class Program
//{
//    static void Main(string[] args)
//    {
//        List<int> list = new() { 85, 92, 78, 95, 88, 70, 100, 65 };
//        Console.Write("Print the collection: ");
//        foreach (int i in list)
//        {
//            Console.Write($" {i}");
//        }
//        Console.WriteLine();

//        Console.Write($"Count:{list.Count}");
//        Console.WriteLine();
//        Console.Write($"First grade:{list[0]}");
//        Console.WriteLine();
//        Console.Write($"Last grade:{list[list.Count - 1]}");
//        Console.WriteLine();
//        list.Sort();
//        Console.Write("Sort the grades: ");
//        foreach (int i in list)
//        {
//            Console.Write($" {i}");
//        }
//        Console.WriteLine();

//        int firstAbove90 = list.FirstOrDefault(x => x > 90);
//        Console.WriteLine();
//        var failingGrades = list.Where(x => x < 75);

//        Console.Write("Failing grades: ");
//        foreach (var grade in failingGrades)
//        {
//            Console.Write($" {grade}");
//        }
//        Console.WriteLine();    

//        Console.WriteLine($"First grade above 90: {firstAbove90}");

//        list.RemoveAll(x => x < 75);
//        Console.WriteLine();
//        Console.Write("Remove grades below 75: ");
//        foreach (int i in list)
//        {
//            Console.Write($" {i}");
//        }
//        Console.WriteLine();

//        if (list.Contains(100))
//        {
//            Console.WriteLine("The collection contains a perfect score of 100.");
//        }
//        else
//        {
//            Console.WriteLine("The collection does not contain a perfect score of 100.");
//        }
//        Console.WriteLine();

//        bool has100 = list.Any(x => x == 100);

//        Console.WriteLine($"Is there a grade = 100? {has100}");
//        Console.WriteLine();

//        var gradeStrings = list.Select(x => $"Grade: {x}").ToList();

//        foreach (var item in gradeStrings)
//        {
//            Console.WriteLine(item);
//        }



//    }
//}
#endregion

#region Exercise 2: Leaderboard
//using static System.Formats.Asn1.AsnWriter;

//class Program
//{
//    static void Main(string[] args)
//    {
//        SortedList<string, int> leaderboard = new()
//        {
//            ["Ahmed"] = 500,
//            ["Sara"] = 200,
//            ["Ali"] = 800,
//            ["Mona"] = 350
//        };
//        foreach (var entry in leaderboard)
//        {
//            Console.WriteLine($"{entry.Key}: {entry.Value}");
//        }
//        Console.WriteLine();

//        string firstKey = leaderboard.Keys[0];
//        Console.WriteLine($"First player: {firstKey}");
//        int firstVal = leaderboard.Values[0];
//        Console.WriteLine($"Last player: {firstVal}");
//        Console.WriteLine();

//        bool any = leaderboard.ContainsValue(500);
//        Console.WriteLine($"Is there a player with score 500? {any}");
//        Console.WriteLine();

//        if (leaderboard.TryGetValue("PlayerName", out int score))
//        {
//            Console.WriteLine($"Score: {score}");
//        }
//        else
//        {
//            Console.WriteLine("Player not found");
//        }
//        Console.WriteLine();

//        leaderboard.Remove("Sara");
//        Console.WriteLine("After removing Sara:");
//        foreach (var entry in leaderboard)
//        {
//            Console.WriteLine($"{entry.Key}: {entry.Value}");
//        }


//    }
//}
#endregion

#region Exercise 3: Phone Book
//class Program
//{
//    static void Main(string[] args)
//    {
//        Dictionary<string, string> contacts = new()
//{
//    { "Ahmed", "01012345678" },
//    { "Mona",  "01123456789" },
//    { "Omar",  "01234567890" },
//    { "Sara",  "01598765432" }
//};
//        foreach (var contact in contacts)
//        {
//            Console.WriteLine($"{contact.Key}: {contact.Value}");
//        }
//        Console.WriteLine();

//        try
//        {
//            // محاولة إضافة اسم موجود بالفعل
//            contacts.Add("Ahmed", "01987654321");
//        }
//        catch (ArgumentException ex)
//        {
//            Console.WriteLine($"Error: {ex.Message}");
//        }
//        Console.WriteLine();

//        bool added = contacts.TryAdd("Ahmed", "01987654321");
//        Console.WriteLine($"Was the new contact added? {added}");

//        if (contacts.TryGetValue("Ali", out string phone))
//        {
//            Console.WriteLine(contacts);
//        }
//        else
//        {
//            Console.WriteLine("Contact not found");

//        }
//        Console.WriteLine();



//        string phon = contacts.TryGetValue("Ali", out var number) ? number : "Not Found";

//        Console.WriteLine($"Ali's number: {phon}");
//        Console.WriteLine();

//        foreach (var contact in contacts)
//        {
//            Console.WriteLine($"Keys:{contact.Key}\nValues:{contact.Value}");
//        }
//    }
//}
#endregion

#region Exercise 4: Unique Email Validator
//class program
//{
//    static void Main(string[] args)
//    {
//        HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
//        set.Add("ahmed@test.com");
//        set.Add("AHMED@test.com");
//        set.Add("sara@test.com");
//        set.Add("Sara@Test.Com");
//        Console.WriteLine($"Number of unique emails: {set.Count}");

//        foreach (var email in set)
//        {
//            Console.WriteLine(email);
//        }
//        Console.WriteLine();

//        HashSet<int> A = new() { 1, 2, 3, 4, 5 };
//        HashSet<int> B = new() { 4, 5, 6, 7, 8 };

//        A.UnionWith(B);
//        Console.WriteLine("Union of A and B:");
//        foreach (var item in A)
//        {
//            Console.Write($"{item} ");
//        }
//        Console.WriteLine();

//        A.IntersectWith(B);
//        Console.WriteLine("Intersection of A and B:");
//        foreach (var item in A)
//        {
//            Console.Write($"{item} ");
//        }
//        Console.WriteLine();

//        A.ExceptWith(B);
//        Console.WriteLine("Difference of A and B:");
//        foreach (var item in A)
//        {
//            Console.Write($"{item} ");
//        }
//        Console.WriteLine();

//        A.SymmetricExceptWith(B);
//        Console.WriteLine("Symmetric Difference of A and B:");
//        foreach (var item in A)
//        {
//            Console.Write($"{item} ");
//        }
//        Console.WriteLine();

//        bool isSubset = A.IsSubsetOf(B);
//        Console.WriteLine($"Is A a subset of B? {isSubset}");

//    }
//}
#endregion

#region Exercise 5: Print Queue Simulator
//class Program
//{
//    static void Main(string[] args)
//    {
//        Queue<string> printQueue = new();
//        printQueue.Enqueue("Report.pdf");
//        printQueue.Enqueue("Invoice.pdf");
//        printQueue.Enqueue("Letter.docx");
//        printQueue.Enqueue("Resume.pdf");
//        printQueue.Enqueue("Photo.jpg");
//        Console.WriteLine("Print Queue:");
//        foreach (var job in printQueue)
//        {
//            Console.WriteLine(job);
//        }
//        Console.WriteLine();

//        Console.WriteLine("The count of print jobs: " + printQueue.Count);
//        Console.WriteLine();

//        string nextJob = printQueue.Peek();
//        Console.WriteLine("Next job to print: " + nextJob);
//        Console.WriteLine();

//        string printedJob = printQueue.Dequeue();
//        Console.WriteLine("Printed job: " + printedJob);
//        Console.WriteLine();

//        Console.WriteLine("Print Queue after printing one job:");
//        foreach (var job in printQueue)
//        {
//            Console.WriteLine(job);
//        }
//        Console.WriteLine();

//        string TryDequeue = printQueue.TryDequeue(out string jobName) ? jobName : "No jobs to print";
//        Console.WriteLine("Trying to dequeue: " + TryDequeue);

//    }
//}
#endregion

#region Exercise 6: Browser History (Undo)
//class Program
//{
//    static void Main(string[] args)
//    {
//        Stack<string> history = new();
//        history.Push("google.com");
//        history.Push("github.com");
//        history.Push("stackoverflow.com");
//        history.Push("youtube.com");
//        history.Push("claude.ai");
//        Console.WriteLine("Browser History:");
//        foreach (var url in history)
//        {
//            Console.WriteLine(url);
//        }
//        Console.WriteLine();

//        Console.WriteLine("Current page: " + history.Peek());
//        Console.WriteLine();

//        for (int i = 0; i < 3; i++)
//        {
//            string lastVisited = history.Pop();
//            Console.WriteLine("Going back from: " + lastVisited);
//        }
//        Console.WriteLine();

//        string TryPop = history.TryPop(out string currentPage) ? currentPage : "No more history";
//        Console.WriteLine("Trying to go back: " + TryPop);

//    }
//}
#endregion