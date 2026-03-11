using System;
using System.Collections.Generic;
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

        public enum SOLUTION_TYPE { NAIVE, EFFICIENT };
        public static SOLUTION_TYPE solType = SOLUTION_TYPE.EFFICIENT;

        //Your Code is Here:
        //==================
        /// <summary>
        /// find the TOTAL NUMBER of different ways that numbers can be combined from K to be equal to ‘N’ 
        /// </summary>
        /// <param name="N">target number</param>
        /// <param name="numbers">array of possible numbers to be used [1-based]</param>
        /// <returns>total number of combinations from "numbers" that sum-up to "N"</returns>
        static public long RequiredFunction(int N, int[] numbers) {
            int[] dp = new int[N + 1]; dp[0] = 1; 
            foreach (int num in numbers) 
                for (int i = num; i <= N; i++) 
                    dp[i] += dp[i - num]; 
            return dp[N] / 2; 
        } 
        #endregion
    }
}
