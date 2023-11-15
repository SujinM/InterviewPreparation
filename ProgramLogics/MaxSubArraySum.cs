using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InterviewPreparation.ProgramLogics
{
    public class MaxSubArraySum
    {
        public static int FindMaxSubArraySum(int[] nums){
            int currentSum = nums[0];
            int maxSum = nums[0];
            for(int i=1; i<nums.Length; i++){
                currentSum = Math.Max(nums[i],currentSum + nums[i]);
                maxSum = Math.Max(maxSum,currentSum);
            }
            return maxSum;
        }
        public static SubarrayResult FindMaxSubArray(int[] nums)
        {
            int currentSum = nums[0];
            int maxSum = nums[0];
            int startIndex = 0;
            int endIndex = 0;
            int tempStartIndex = 0;

            for(int i=0; i<nums.Length; i++){
                if(nums[i] > currentSum + nums[i]){
                    currentSum = nums[i];
                    tempStartIndex = i;
                }
                else{
                    currentSum += nums[i];
                }
                if(currentSum > maxSum){
                    maxSum = currentSum;
                    startIndex = tempStartIndex;
                    endIndex = i;
                }
            }

            return  new SubarrayResult(startIndex,endIndex,maxSum);
        }

    }
    public class SubarrayResult
        {
            public int StartIndex {get;}
            public int EndIndex {get;}
            public int MaxSum {get;}

            public SubarrayResult(int statIndex, int endIndex, int maxSum)
            {
                StartIndex = statIndex;
                EndIndex = endIndex;
                MaxSum = maxSum;
            }

        }
}

/*

Explain Kadane's algorithm

Kadane's algorithm is an efficient algorithm for finding the maximum sum contiguous subarray within a one-dimensional array of numbers. It is a dynamic programming approach that works by maintaining the maximum subarray sum ending at each position in the array. The key idea is to keep track of the maximum subarray sum up to the current element and update it at each step.

Here's a step-by-step explanation of Kadane's algorithm:

Initialization:
Initialize two variables: currentSum and maxSum. Set both to the value of the first element in the array.
Iterative Process:
Iterate through the array starting from the second element.
For each element at position i:
Update currentSum:
Set currentSum to the maximum of the current element or the sum of the current element and the previous currentSum.
This step effectively decides whether to start a new subarray or extend the existing one.
Update maxSum:
Set maxSum to the maximum of the current maxSum and the updated currentSum.
Final Result:
After the iteration, the variable maxSum contains the maximum sum of a subarray within the given array.
Here's a simplified implementation of Kadane's algorithm in pseudocode:

plaintext
Copy code
maxSum = currentSum = array[0]

for i = 1 to length(array) - 1
    currentSum = max(array[i], currentSum + array[i])
    maxSum = max(maxSum, currentSum)

return maxSum
This algorithm has a time complexity of O(n), where n is the size of the input array, making it very efficient for finding the maximum subarray sum.
It is widely used in practice for its simplicity and effectiveness.

 --------------------------------------------
| Which application use maximum subarray sum |
 --------------------------------------------

 The maximum subarray sum problem has various applications in different fields, including computer science, finance, and signal processing. Here are a few examples:

Financial Analysis:
In finance, the maximum subarray sum can be used to analyze the performance of an investment portfolio. It helps identify the best time to buy or sell assets to maximize returns.
Stock Market Analysis:
Traders and analysts may use maximum subarray sum algorithms to find the most profitable time periods for buying and selling stocks. The subarray sum could represent the net gain or loss over a certain period.
Image Processing:
In image processing, the maximum subarray sum can be used for feature detection or pattern recognition. It helps identify regions of interest with the maximum intensity or specific patterns within an image.
Genomic Sequence Analysis:
In bioinformatics, the maximum subarray sum can be applied to analyze genomic sequences. It helps identify regions with significant variations or patterns in DNA sequences.
Signal Processing:
In signal processing, the maximum subarray sum can be utilized to analyze time-series data. For example, it can be applied to identify periods of significant signal strength or unusual patterns in a signal.
Resource Management:
The maximum subarray sum can be used in resource management scenarios. For instance, in project scheduling, it could represent the maximum profit or efficiency that can be achieved within a specific time frame.
Contiguous Memory Allocation:
In computer science, algorithms related to the maximum subarray sum can be applied to problems like contiguous memory allocation. It helps optimize the allocation of contiguous memory blocks.
Machine Learning:
In machine learning, the maximum subarray sum problem can be part of feature engineering, where it aids in identifying relevant features or subsets of features that contribute most to the predictive performance of a model.
*/