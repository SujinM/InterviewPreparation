using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InterviewPreparation.ProgramLogics
{
    /* 
Sample Input
1 2 3 4 5
Sample Output
10 14
    
For example, if the array is [1, 2, 3, 4, 5], the minimum sum would be 1 + 2 + 3 + 4, 
and the maximum sum would be 2 + 3 + 4 + 5. 
So, the output would be 10 for the minimum sum and 14 for the maximum sum.
    */
    public class MinMaxSum
    {
        public static (int,int) FindMinMaxSum(int[] arr)
        {
            Array.Sort(arr);

            int minSum = arr.Take(4).Sum();
            int maxSum = arr.Skip(1).Sum();

            return(minSum,maxSum);
        }

        public static void FindMinMaxSum(List<int> arr,out int minSum, out int maxSum)
        {
            var sum = 0;
            var min = int.MaxValue;
            var max = 0;

            for (int i=0; i<arr.Count; i++)
            {
                sum += arr[i];
                if(arr[i] < min){
                    min = arr[i];
                }
                    
                if (arr[i] > max){
                    max = arr[i];
                }     
            }
            minSum =sum-max;
            maxSum =sum-min;
        }
    }
}

/*

Which algorithm used in minimum and maximum sum

Kadane's Algorithm:
Kadane's algorithm is a dynamic programming approach that efficiently computes the maximum subarray sum. 
It works by maintaining the maximum subarray sum ending at each position in the array. 
The key idea is to keep track of the maximum subarray sum up to the current element and update it at each step.

Pseudocode:

maxSum = currentSum = array[0]

for i = 1 to length(array) - 1
    currentSum = max(array[i], currentSum + array[i])
    maxSum = max(maxSum, currentSum)
return maxSum

In the context of finding the minimum sum, variations of Kadane's algorithm can be used as well.
 For example, by changing how the currentSum is updated, you can adapt the algorithm to find the minimum subarray sum.

Adaptation for Minimum Sum:
Here's an adaptation for finding the minimum subarray sum:

Pseudocode:

minSum = currentSum = array[0]

for i = 1 to length(array) - 1
    currentSum = min(array[i], currentSum + array[i])
    minSum = min(minSum, currentSum)

return minSum

In both cases, the key concept is to iterate through the array,
updating a variable (maxSum or minSum) to keep track of the maximum or minimum subarray sum encountered so far. 
The currentSum is updated at each step, considering whether to start a new subarray or extend the existing one.

These algorithms are widely used due to their simplicity and efficiency, 
with a time complexity of O(n) where n is the size of the input array.


Application of minimum and maximum sum

The problems related to finding the minimum and maximum sums of subarrays have various practical applications in different domains. Here are a few examples:

1. Finance and Investment:
In finance, the minimum and maximum subarray sums can be used to analyze the performance of investment portfolios. 
Identifying periods of low and high returns can guide investment decisions.
2. Stock Market Analysis:
Traders might use the minimum and maximum subarray sums to analyze stock price movements. 
Knowing the best and worst consecutive periods can influence trading strategies.
3. Resource Allocation:
In resource management, finding the minimum and maximum subarray sums can be applied to problems 
such as allocating resources over a certain period, aiming to minimize costs or maximize efficiency.
4. Energy Consumption:
Analyzing energy consumption patterns using minimum and maximum subarray sums can help identify peak and off-peak periods. 
This information is valuable for optimizing energy distribution.
5. Signal Processing:
In signal processing, minimum and maximum subarray sums can be used to analyze signal strength variations over time, 
helping to identify significant periods or anomalies.
6. Genomic Sequence Analysis:
In bioinformatics, finding minimum and maximum subarray sums can be applied to analyze genomic sequences. 
Identifying regions with extreme values may indicate important genetic variations.
7. Network Traffic Analysis:
Analyzing network traffic using these algorithms can help identify periods of high and low activity, 
which is valuable for network optimization and security.
8. Project Scheduling:
In project management, minimum and maximum subarray sums can be used to analyze resource usage over time. 
This information aids in scheduling tasks efficiently.
9. Data Compression:
Algorithms related to minimum and maximum subarray sums can be used in data compression techniques to identify and 
represent significant patterns in the data.
10. Machine Learning Feature Engineering:
These algorithms can be part of feature engineering in machine learning. 
They help identify relevant features or subsets of features that contribute most to predictive models.

*/