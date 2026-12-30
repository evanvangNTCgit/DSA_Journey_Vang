using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace LeetCodeVang
{
    public static class AddTwoNumbers
    {
        public static void Main(string[] args)
        {
            ListNode l = new ListNode(9);

            ListNode head = new ListNode(1);
            head.next = new ListNode(0);
            head.next.next = new ListNode(0);
            head.next.next.next = new ListNode(0);
            head.next.next.next.next = new ListNode(0);
            head.next.next.next.next.next = new ListNode(0);
            head.next.next.next.next.next.next = new ListNode(0);
            head.next.next.next.next.next.next.next = new ListNode(0);
            head.next.next.next.next.next.next.next.next = new ListNode(0);
            head.next.next.next.next.next.next.next.next.next = new ListNode(1);

            var testing = AddTwoNumbersSol(head, l);
        }

        /*
         * Given two NON-EMPTY linked lists to represent two non-negative integers.
         * The digits are sotred in reverse order,
         * each node contains a sigle digit.
         * 
         * Add the two numbers and return the sum as a linked list.
         * 
         * Input: l1 = [2,4,3], l2 = [5,6,4]
         * Output: [7,0,8]
         * Explanation: 342 + 465 = 807.
         */
        public static ListNode AddTwoNumbersSol(ListNode l1, ListNode l2)
        {
            BigInteger num1 = ListToInt(l1);
            BigInteger num2 = ListToInt(l2);

            BigInteger sum = num1 + num2;

            // Edge case for a sum of zero return a listnode of just 0.
            if (sum == 0)
                return new ListNode(0);

            ListNode top = null;
            ListNode temp = null;

            // Go through each digit.
            while(sum >= 1)
            {
                var modu = sum % 10;
                int digit = (int)modu;

                if (temp is null)
                {
                    temp = new ListNode(digit);
                    top = temp;
                }
                else
                {
                    temp.next = new ListNode(digit);
                    temp = temp.next;
                }

                sum /= 10;
            }

            return top;
        }

        public static BigInteger ListToInt(ListNode ln)
        {
            if (ln.next != null)
            {
                BigInteger val = ListToInt(ln.next);
                return ((val * 10) + ln.val);
            }
            else
            {
                return ln.val;
            }
        }
    }


    public class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode(int val = 0, ListNode next = null)
        {
            this.val = val;
            this.next = next;
        }
    }
}
