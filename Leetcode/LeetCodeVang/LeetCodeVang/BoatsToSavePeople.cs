using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace LeetCodeVang
{
    /*
     * Given an integer array people wher people[i] is the weight of i-th person.
     * Also an infinite number of boats where each boat can carry a maximum weight of  limit.
     * Each boat carries at most TWO people at teh same time, provided the sum of the weight ot these people is at most the limit.
     * 
     * Return the minimum number of boats to carry every given person.
     * 
     * Input: people = [5,1,4,2], limit = 6
     * Output: 2, boat 1: [5,1] boat 2: [4,2]
     * 
     * Input: people = [1,3,2,3,2], limit = 3
     * Output: 4
     * boat 1: [3], boat 2: [3], boat 3: [1,2], boat 4: [2]
     */
    public static class BoatsToSavePeople
    {
        public static void Main(string[] args)
        {
            var test = BoatsToSavePeople.NumRescueBoats([1, 3, 2, 3, 2], 3);
        }

        // [1,2,2,3,3], limit = 3;
        public static int NumRescueBoats(int[] people, int limit)
        {
            // Sort for a better usage of two pointer 
            for(int i = 0; i < people.Length; i++)
            {
                for(int j = i + 1; j < people.Length; j++)
                {
                    if (people[i] > people[j])
                    {
                        var temp = people[i];
                        people[i] = people[j];
                        people[j] = temp;
                    }
                }
            }

            int boatsNeeded = 0;
            int l = 0;
            int r = people.Length - 1;

            while(l <= r)
            {
                if (people[r] > limit)
                {
                    r--;
                    continue;
                }
                if(people[r] == limit)
                {
                    boatsNeeded++;
                    r--;
                    continue;
                }
                if((people[l] + people[r]) > limit)
                {
                    // Meaning right simply cannot get on a boat with someone. So give right a boat and continue on...
                    r--;
                    boatsNeeded++;
                    continue;
                }
                if((people[l] + people[r]) <= limit)
                {
                    // Both can now come together!
                    l++;
                    r--;
                    boatsNeeded++;
                    continue;
                }
            }

            return boatsNeeded;
        }
    }
}
