using System;

namespace LinkedListnodes
{
    public class ListNode
    {
        public int val;
        public ListNode next;

        public ListNode(int value = 0, ListNode nextNode = null)
        {
            val = value;
            next = nextNode;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Example: [1,2,6,3,4,5,6], val = 6
            ListNode head = new ListNode(1,
                new ListNode(2,
                new ListNode(6,
                new ListNode(3,
                new ListNode(4,
                new ListNode(5,
                new ListNode(6)))))));

            Console.WriteLine("Original list:");
            PrintList(head);

            head = RemoveElements(head, 6);

            Console.WriteLine("After removing 6:");
            PrintList(head);
        }

        static ListNode RemoveElements(ListNode head, int val)
        {
            ListNode dummy = new ListNode(0, head);
            ListNode current = dummy;

            while (current.next != null)
            {
                if (current.next.val == val)
                {
                    current.next = current.next.next;
                }
                else
                {
                    current = current.next;
                }
            }

            return dummy.next;
        }

        static void PrintList(ListNode head)
        {
            while (head != null)
            {
                Console.Write(head.val);
                if (head.next != null) Console.Write(" -> ");
                head = head.next;
            }
            Console.WriteLine();
        }
    }
}