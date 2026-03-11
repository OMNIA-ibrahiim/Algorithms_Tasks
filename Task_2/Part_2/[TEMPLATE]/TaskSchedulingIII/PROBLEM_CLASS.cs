using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem
{
    // *****************************************
    // DON'T CHANGE CLASS OR FUNCTION NAME
    // YOU CAN ADD FUNCTIONS IF YOU NEED TO
    // *****************************************
    public static class PROBLEM_CLASS
    {
        #region YOUR CODE IS HERE 

        enum SOLUTION_TYPE { NAIVE, EFFICIENT };
        static SOLUTION_TYPE solType = SOLUTION_TYPE.EFFICIENT;

        //Your Code is Here:
        //==================
        /// <summary>
        /// Schedule K tasks out of N while maximizing the total profit
        /// </summary>
        /// <param name="D">deadline of each process</param>
        /// <param name="P">profit of each process</param>
        /// <returns>max total profit</returns>
        static public double RequiredFunction(int[] D, int[] P) { return solve(D, P); }
        static int solve(int[] D, int[] P) { 
            int N = D.Length;
            List<(int profit, int deadline)> tasks = new List<(int, int)>();
            int max_deadline = 0; for (int i = 0; i < N; i++) {
                tasks.Add((P[i], D[i]));
                max_deadline = Math.Max(max_deadline, D[i]);
            }
            tasks.Sort((a, b) => b.profit.CompareTo(a.profit));
            List<int> slots = new List<int>(); 
            for (int i = 0; i < max_deadline; i++) 
                slots.Add(i); int sum = 0; 
            foreach (var task in tasks) { 
                int idx = binarySearch(slots, task.deadline);
                if (idx != -1) { 
                    sum += task.profit; 
                    slots.RemoveAt(idx);
                }
            } 
            return sum;
        }
        static int binarySearch(List<int> slots, int deadline) {
            int left = 0, right = slots.Count - 1, bestIdx = -1; 
            while (left <= right) { 
                int mid = (left + right) / 2; 
                if (slots[mid] < deadline) { 
                    bestIdx = mid; 
                    left = mid + 1; 
                } else { 
                    right = mid - 1; 
                } 
            } 
            return bestIdx; 
        }
        #endregion
    }
}
