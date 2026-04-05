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
         }

    }
}