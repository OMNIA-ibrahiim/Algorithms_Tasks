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

        //Your Code is Here:
        //==================
        /// <summary>
        /// Use the merge and the insertion sort to sort a given N array
        /// </summary>
        /// <param name="numbers">Array to be sorted</param>
        /// <param name="N">The array size</param>
        /// <param name="threshold">The merge insertion threshold at which insertion sort starts to complete the sorting process</param>
        /// <returns>The sorted array</returns>
        static public float[] RequiredFunction(float[] numbers, int N, int threshold) { MergeSort(numbers, 0, N - 1, threshold); return numbers; }
        static void MergeSort(float[] numbers, int l, int r, int threshold) {
            if (l >= r) return;
            if (r - l + 1 <= threshold) { 
                InsertionSort(numbers, l, r); 
                return;
            } 
            int mid = l + (r - l) / 2; 
            MergeSort(numbers, l, mid, threshold); 
            MergeSort(numbers, mid + 1, r, threshold);
            Merge(numbers, l, mid, r);
        }
        static void InsertionSort(float[] numbers, int l, int r) { for (int i = l + 1; i <= r; i++) { 
                float key = numbers[i]; 
                int j = i - 1; 
                while (j >= l && numbers[j] > key) {
                    numbers[j + 1] = numbers[j]; 
                    j--; 
                }
                numbers[j + 1] = key; 
            } 
        }
        static void Merge(float[] numbers, int l, int mid, int r) { int leftSize = mid - l + 1; 
            int rightSize = r - mid; 
            float[] left = new float[leftSize]; float[] right = new float[rightSize];
            Array.Copy(numbers, l, left, 0, leftSize); Array.Copy(numbers, mid + 1, right, 0, rightSize);
            int i = 0, j = 0, k = l; 
            while (i < leftSize && j < rightSize) {
                if (left[i] <= right[j]) numbers[k++] = left[i++];
                else numbers[k++] = right[j++]; 
            } 
            while (i < leftSize) numbers[k++] = left[i++];
            while (j < rightSize) numbers[k++] = right[j++]; 
        }
        #endregion
    }
}
