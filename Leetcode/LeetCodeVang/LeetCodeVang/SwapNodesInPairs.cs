using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace LeetCodeVang
{
    /*
     * Could not make this a static class for testing.
     * Since I need a top variable to change for each usage of the method.
     */
    public class SwapNodesInPairs
    {
        public static void Main(string[] args)
        {
            ListNode ln4 = new ListNode(4);
            ListNode ln3 = new ListNode(3,ln4);
            ListNode ln2 = new ListNode(2,ln3);
            ListNode ln1 = new ListNode(1,ln2);

            var test = new SwapNodesInPairs();

            var node = test.SwapPairs(ln1);

            while(node is not null)
            {
                Console.WriteLine(node.val);
                node = node.next;
            }

            Console.ReadLine();
        }

        /*
         * Given a linked list,
         * Swap every two adjacent nodes and return its head.
         * Solve the problem without modifying the values in the list node(s)
         * Meaning the nodes themselves in the list need to be changed not just the value.
         * 
         * Swap Example
         * [1,2,3] -> [2,1,3]
         * Notice 2 is now behind 1, Every other gets swapped
         */
        private ListNode top = null;
        public ListNode SwapPairs(ListNode head)
        {
            // base case:
            if (head is null)
            {
                if (top is not null) return top;
                else return head;
            }
            if(head.next is null)
            {
                if (top is null) return head;
                else return top;
            }

            // Make the initial first swap before doing recursion.
            if (top is null)
            {
                top = head.next;

                var temp = head.next.next;
                head.next.next = head;
                head.next = temp;
            }

            // Recursion code.
            if (head.next is null || head.next.next is null) return top;

            // Swap the ahead pair and remember to keep list connected.
            var node = head.next.next.next;
            var temp2 = head.next;

            head.next = head.next.next;
            head.next.next = temp2;
            temp2.next = node;

            return SwapPairs(head.next.next);
        }
    }
}
