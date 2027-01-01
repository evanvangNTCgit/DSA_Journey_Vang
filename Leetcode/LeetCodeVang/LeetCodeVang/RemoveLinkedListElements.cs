using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCodeVang
{
    public static class RemoveLinkedListElements
    {
        public static void Main(string[] args)
        {
            ListNode ln6 = new ListNode(6);
            ListNode ln5 = new ListNode(5, ln6);
            ListNode ln4 = new ListNode(4, ln5);
            ListNode ln3 = new ListNode(6, ln4);
            ListNode ln2 = new ListNode(2, ln3);
            ListNode ln = new ListNode(1, ln2);

            var test = RemoveElements(ln, 6);
            Console.WriteLine("HI");
        }

        /*
         * Given the head of a linked list, and an integer val,
         * Remove all nodes of the linked list that has Node.val == val,
         * and return the new head.
         * 
         * Input: head = [1,2,6,3,4,5,6], val = 6
         * Output: [1,2,3,4,5]
         */
        public static ListNode RemoveElements(ListNode head, int val)
        {
            if (head is null) return null;

            /*
             * Doing a recursive call works here because as you
             * work your way back up the call stack, next will not equal val.
             */
            ListNode next = RemoveElements(head.next, val);
            if (head.val == val) return next;
            head.next = next;

            return head;
        }
    }
}
