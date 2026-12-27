using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCodeVang
{
    public static class ConcatenationOfArray
    {
        /*
         * Given an integer array nums of length N.
         * Create an array ans of length 2n
         * where ans[i] == nums[i] and ans[i + n] == nums[i] 
         * for 0 <= i < n (0 indexed)
         * 
         * Input: nums = [1,4,1,2]
         * Output: [1,4,1,2,1,4,1,2]
         * 
         * Input: nums = [22,21,20,1]
         * Output: [22,21,20,1,22,21,20,1]
         */
        public static int[] GetConcatenation(int[] nums)
        {
            // Array of length 2n.
            int[] newArr = new int[nums.Length * 2];

            for(int i = 0; i < nums.Length; i++)
            {
                newArr[i] = nums[i];
                newArr[i + nums.Length] = nums[i];
            }

            return newArr;
        }
    }
}
