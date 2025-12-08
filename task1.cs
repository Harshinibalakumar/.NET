using System;
namespace Transaction
{
    class TransactionAnalayser
    {
        static void Main(string[] args)
        { 
        string transactionid = "TN2347850167";
        double amount = 1000000.75;
        bool isinternational = true;
        double customerrating = 4.75;
        DateTime transactiontime = DateTime.Now;
        int rewardpoints = 1235;

       
            Console.WriteLine($"Transaction Id:{transactionid}");
            Console.WriteLine($"Amount :{amount}");
            Console.WriteLine($"IsInternational:{isinternational}");
            Console.WriteLine($"CustomerRating:{customerrating}");
            Console.WriteLine($"Transaction Timestamp:{transactiontime}");
            Console.WriteLine($"RewardPoints:{rewardpoints}");
        }
    }
}
