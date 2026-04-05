namespace Assignment_Session03_AdvancedC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1
            //// 1-Create Collection
            //List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

            //// 2- Print collection, count, first, last
            //Console.WriteLine("All Grades:");
            //foreach (var g in grades)
            //    Console.Write(g + " ");

            //Console.WriteLine($"\nCount: {grades.Count}");
            //Console.WriteLine($"First Grade: {grades.First()}");
            //Console.WriteLine($"Last Grade: {grades.Last()}");

            //// 3- Sort ascending
            //grades.Sort();
            //Console.WriteLine("\nSorted Grades:");
            //grades.ForEach(g => Console.Write(g + " "));

            //// 4- First grade above 90
            //int firstAbove90 = grades.FirstOrDefault(g => g > 90);
            //Console.WriteLine($"\nFirst Grade > 90: {firstAbove90}");

            //// 5-All grades below 75
            //var failingGrades = grades.Where(g => g < 75).ToList();
            //Console.WriteLine("Failing Grades (<75):");
            //failingGrades.ForEach(g => Console.Write(g + " "));

            //// 6- Remove failing grades
            //grades.RemoveAll(g => g < 75);
            //Console.WriteLine("\nAfter Removing Failing Grades:");
            //grades.ForEach(g => Console.Write(g + " "));

            //// 7-Check if any grade equals 100
            //bool has100 = grades.Any(g => g == 100);
            //Console.WriteLine($"\nContains 100? {has100}");

            //// 8- Transform to List<string>
            //List<string> gradeStrings = grades.Select(g => $"Grade: {g}").ToList();
            //Console.WriteLine("\nString List:");
            //gradeStrings.ForEach(s => Console.WriteLine(s));

            #endregion
            #region Exercise 2
            //    // 1- Create Leaderboard (Sorted by score automatically)
            //    SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>()
            //{
            //    {500, "Ahmed"},
            //    {200, "Sara"},
            //    {800, "Ali"},
            //    {350, "Mona"}
            //};

            //    // 2- Print all entries (sorted)
            //    Console.WriteLine("Leaderboard:");
            //    foreach (var player in leaderboard)
            //    {
            //        Console.WriteLine($"Score: {player.Key}, Name: {player.Value}");
            //    }

            //    // 3- First key and first value
            //    Console.WriteLine($"\nFirst Score: {leaderboard.First().Key}");
            //    Console.WriteLine($"First Player: {leaderboard.First().Value}");

            //    // 4- Check if score 500 exists
            //    bool has500 = leaderboard.ContainsKey(500);
            //    Console.WriteLine($"\nContains score 500? {has500}");

            //    // 5- Safely get player with score 999
            //    if (leaderboard.TryGetValue(999, out string? player999))
            //        Console.WriteLine($"Player with score 999: {player999}");
            //    else
            //        Console.WriteLine("Score 999 not found");

            //    // 6- Remove player with score 200
            //    leaderboard.Remove(200);

            //    Console.WriteLine("\nAfter removing score 200:");
            //    foreach (var player in leaderboard)
            //    {
            //        Console.WriteLine($"Score: {player.Key}, Name: {player.Value}");
            //    }
            #endregion
            #region Exercise 3

            //     // 1. Create Phone Book
            //Dictionary<string, string> phoneBook = new Dictionary<string, string>()
            //{
            //    {"Ahmed", "01011111111"},
            //    {"Sara", "01022222222"},
            //    {"Ali", "01033333333"},
            //    {"Mona", "01044444444"}
            //};

            //// 2. Add or Update using []
            //phoneBook["Ahmed"] = "01199999999"; // update
            //phoneBook["Omar"] = "01055555555";  // add

            //// 3. Add duplicate using Add()
            //try
            //{
            //    phoneBook.Add("Sara", "01200000000"); // duplicate key
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Error: {ex.Message}");
            //}

            //// 4. Add duplicate using TryAdd()
            //bool added = phoneBook.TryAdd("Ali", "01211111111");
            //Console.WriteLine($"TryAdd Ali success? {added}");

            //// 5. Search for non-existing contact
            //if (phoneBook.ContainsKey("Youssef"))
            //    Console.WriteLine("Youssef found");
            //else
            //    Console.WriteLine("Youssef not found");

            //// 6. Get contact with fallback
            //string result = phoneBook.ContainsKey("Youssef") 
            //                ? phoneBook["Youssef"] 
            //                : "Not Found";
            //Console.WriteLine($"Youssef: {result}");

            //// 7. Print all Keys
            //Console.WriteLine("\nAll Names:");
            //Console.WriteLine(string.Join(" ", phoneBook.Keys));

            //// 8. Print all Values
            //Console.WriteLine("All Phone Numbers:");
            //Console.WriteLine(string.Join(" ", phoneBook.Values));
            #endregion

            #region Exercise 4

            //    // 1-Case-insensitive HashSet
            //    HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            //{
            //    "ahmed@test.com",
            //    "AHMED@test.com",
            //    "sara@test.com",
            //    "Sara@Test.Com"
            //};

            //    // 2- Print Count
            //    Console.WriteLine($"Email Count: {emails.Count}");

            //    Console.WriteLine("Stored Emails:");
            //    foreach (var email in emails)
            //        Console.WriteLine(email);

            //    // 3- Sets A and B
            //    HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            //    HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

            //    // Union
            //    var union = new HashSet<int>(setA);
            //    union.UnionWith(setB);
            //    Console.WriteLine("\nUnion:");
            //    Console.WriteLine(string.Join(" ", union));

            //    // Intersection
            //    var intersect = new HashSet<int>(setA);
            //    intersect.IntersectWith(setB);
            //    Console.WriteLine("Intersection:");
            //    Console.WriteLine(string.Join(" ", intersect));

            //    // Except
            //    var except = new HashSet<int>(setA);
            //    except.ExceptWith(setB);
            //    Console.WriteLine("Except (A - B):");
            //    Console.WriteLine(string.Join(" ", except));

            //    // 4- Subset check
            //    HashSet<int> smallSet = new HashSet<int> { 1, 2 };
            //    bool isSubset = smallSet.IsSubsetOf(setA);
            //    Console.WriteLine($"\nIs {{1,2}} subset of A? {isSubset}");
            #endregion
            #region Exercise 5

            //// 1- Create Queue and enqueue documents
            //Queue<string> printQueue = new Queue<string>();

            //printQueue.Enqueue("Report.pdf");
            //printQueue.Enqueue("Invoice.pdf");
            //printQueue.Enqueue("Letter.docx");
            //printQueue.Enqueue("Resume.pdf");
            //printQueue.Enqueue("Photo.jpg");

            //// 2-Print queue contents and count
            //Console.WriteLine("Queue Contents:");
            //foreach (var doc in printQueue)
            //    Console.WriteLine(doc);

            //Console.WriteLine($"Count: {printQueue.Count}");

            //// 3- Peek (next document without removing)
            //Console.WriteLine($"\nNext to print: {printQueue.Peek()}");

            //// 4- Process the queue
            //Console.WriteLine("\nProcessing Queue:");
            //while (printQueue.Count > 0)
            //{
            //    string doc = printQueue.Dequeue();
            //    Console.WriteLine($"Printing: {doc}");
            //}

            //// 5- TryDequeue on empty queue
            //bool success = printQueue.TryDequeue(out string result);

            //Console.WriteLine($"\nTryDequeue success? {success}");
            //Console.WriteLine($"Result: {(result ?? "null")}");
            #endregion

            #region Exercise 6

            //// 1-Push 5 URLs: "google.com", "github.com", "stackoverflow.com", "youtube.com", "claude.ai"

            //Stack<string> history = new Stack<string>();

            //history.Push("google.com");
            //history.Push("github.com");
            //history.Push("stackoverflow.com");
            //history.Push("youtube.com");
            //history.Push("claude.ai");

            //// 2-Use Peek to see the current page (top of stack)

            //Console.WriteLine($"Current Page: {history.Peek()}");

            //// 3-Press "back" 3 times using Pop — print each page you leave

            //Console.WriteLine("\nGoing Back:");
            //for (int i = 0; i < 3; i++)
            //{
            //    string leftPage = history.Pop();
            //    Console.WriteLine($"Leaving: {leftPage}");
            //}

            //// 4-Print the current page after going back

            //Console.WriteLine($"\nCurrent Page after back: {history.Peek()}");

            //// 5-Try TryPop on an empty stack — what happens?

            //while (history.Count > 0)
            //{
            //    history.Pop();
            //}

            //// 6. TryPop on empty stack
            //bool success = history.TryPop(out string? result);

            //Console.WriteLine($"\nTryPop success? {success}");
            //Console.WriteLine($"Result: {(result ?? "null")}");
            #endregion
        }

    }
}