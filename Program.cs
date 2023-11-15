using System;
using System.IO;
using InterviewPreparation.ProgramLogics;

namespace InterviewPreparation
{
    class Program
    {
      public static void Main(string[] acrgs)
      {
        #region  FindMinMaxSum
        // int minSum,maxSum;
        // Console.WriteLine("Enter five space-separated integers:");
        // List<int> arr = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(arrTemp => Convert.ToInt32(arrTemp)).ToList();
        
        
        // MinMaxSum.FindMinMaxSum(arr,out minSum, out maxSum);
        // Console.WriteLine($"{minSum} {maxSum}"); 

        // Console.WriteLine("Enter five space-separated integers:");
        // int[] arr = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();

        // var (minSum,maxSum) = MinMaxSum.FindMinMaxSum(arr);
        // Console.WriteLine($"{minSum} {maxSum}");
        /*  
        Sample Input
            1 2 3 4 5
        Sample Output
            10 14 
        */
        #endregion
        
        #region FindMaxSubArraySum

        // Console.WriteLine("Enter array space-separated integers:");
        // int[] arr = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();        
        // var Sum = MaxSubArraySum.FindMaxSubArraySum(arr);
        // Console.WriteLine($"MaxSubArraySum : {Sum}");

        // SubarrayResult result = MaxSubArraySum.FindMaxSubArray(arr);
        // Console.WriteLine("Maximum Subarray: ");
        // Console.Write("[");
        // for(int i=result.StartIndex; i<=result.EndIndex; i++){
        //     Console.Write($"{arr[i]} ");
        // }
        // Console.Write("]");
        // Console.WriteLine();
        // Console.WriteLine($"MaxSubArraySum : {result.MaxSum}");

        /* 
         input => -2 1 -3 4 -1 2 1 -5 4
         MaxSubArraySum =>  6
        */
        #endregion
      
      
      }
    }
}
