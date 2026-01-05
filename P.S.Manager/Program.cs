using System;
using System.Collections.Generic;

class Programm
{
    static void Main()
    {
        List<int> scores = new List<int>();

        Console.WriteLine("Enter your name:");
        string playerName = Console.ReadLine();

        Console.WriteLine();
        Console.WriteLine($"{playerName}, welcome to the Player Statistics Manager.");
        Console.WriteLine();

        void PrintHeader()
        {          
            Console.WriteLine("===== PLAYER MENU =====");
            Console.WriteLine("1 - Show all scores");
            Console.WriteLine("2 - Add new score");
            Console.WriteLine("3 - Show max score");
            Console.WriteLine("4 - Show sum of scores");
            Console.WriteLine("5 - Show average score");
            Console.WriteLine("6 - Clear all scores");
            Console.WriteLine("0 - Exit");

            Console.WriteLine();
            Console.WriteLine("Choose an option:");                            
        }

        while (true)
        {            
            PrintHeader();
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    PrintScores(scores);
                    break;

                case "2":
                    Console.WriteLine();
                    Console.WriteLine("Enter new score:");
                    int newscore = Convert.ToInt32(Console.ReadLine());
                    Addscore(scores, newscore);
                    break;

                case "3":
                    int maxscore = 0;
                    GetMaxScore(scores, out maxscore);
                    Console.WriteLine();
                    Console.WriteLine($"Your max score is {maxscore}.");
                    Console.WriteLine();
                    break;

                case "4":
                    int summ = 0;
                    GetSum(scores, out summ);
                    Console.WriteLine();
                    Console.WriteLine($"Your sum is {summ}.");
                    Console.WriteLine();
                    break;

                case "5":
                    double average = 0;
                    GetAverageScore(scores, out average);
                    Console.WriteLine();
                    Console.WriteLine($"Your average score is {average}.");
                    Console.WriteLine();
                    break;

                case "6":
                    ClearScores(scores);
                    Console.WriteLine();
                    Console.WriteLine("Excellent, you´ve delete all of your scores.");
                    Console.WriteLine();
                    break;

                case "0":
                    return;                   

                default:
                    Console.WriteLine("Please enter valid value");
                    break;
            }
        }
    }    
    static int Addscore(List<int> scores, int newScore)
    {       
        scores.Add(newScore);
        return newScore;
    }

    static void PrintScores(List<int> scores)
    {
        if (scores.Count == 0)
        {
            Console.WriteLine("You haven´t any score");
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Your scores:");

            for (int i = 0; i < scores.Count; i++)
            {
                Console.WriteLine(scores[i]);
            }
        }       
    }

    static int GetSum(List<int> scores, out int sum)
    {
        sum = 0;

        for (int i = 0; i < scores.Count;i++)
        {
            sum += scores[i];
        }
        return sum;
    }

    static int GetMaxScore(List<int> scores, out int maxScore)
    {
        if (scores.Count == 0)
        {
            maxScore = 0;
            return 0;
        }

        maxScore = scores[0];

        for (int i = 1; i < scores.Count;i++)
        {           
          if (scores[i] > maxScore)
            {
                maxScore = scores[i];
            }  
        }
        return maxScore;
    }

    static double GetAverageScore(List<int> scores, out double averageScore)
    {    
        if (scores.Count == 0)
        {
            averageScore = 0;
            return 0;
        }

        double sum = 0;
        averageScore = 0;

        for (int i = 0; i < scores.Count; i++)
        {
            sum += scores[i];
        }

        averageScore = (double)sum / scores.Count;
        return averageScore;
    }

    static void ClearScores(List<int> scores)
    {
        scores.Clear();
    }

}