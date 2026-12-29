using System;
using System.Collections.Generic;
using System.Text;

namespace Generic_Collection
{
    internal class LinkedList
    {

        public class node
        {
            public int Data;
            public node Next;

            public node(int Data)
            {
                this.Data = Data;
                this.Next = null;
            }
        }

        private node head;

        public void insertAtLast(int data)
        {
            node newNode = new node(data);
            if(head == null)
            {
                head = newNode;
                return;
            }
            node temp = head;

            while(temp.Next != null)
            {
                temp = temp.Next;
            }
            temp.Next = newNode;
        }

        public void InsertAtBeginning(int data)
        {
            node newNode = new node(data);
            newNode.Next = head;
            head = newNode;
        }

        public void Delete(int key)
        {
            if(head == null)
            {
                Console.WriteLine("List is empty");
                return;
            }
            node temp = head;   
            while(temp.Next != null && temp.Data != key)
            {
                temp = temp.Next;
            }

            if(temp.Next == null)
            {
                Console.WriteLine("Value not found");

            }
            else
            {
                temp.Next = temp.Next.Next;
            }
        }

        void display()
        {
            Console.WriteLine("All Elements:");
            node temp = head;
            while (temp.Next != null)
            {
                Console.Write(temp.Data + " --> ");
                temp = temp.Next;
            }
            Console.WriteLine("Null");
        }

        public static void Main(string[] args)
        {
            //Linked List Collection
            LinkedList llist = new LinkedList();

            llist.insertAtLast(10);
            llist.insertAtLast(20);
            llist.insertAtLast(30);
            llist.insertAtLast(40);

            llist.display();
            Console.WriteLine();

            llist.InsertAtBeginning(5);
            llist.display();

            Console.WriteLine();

            llist.Delete(200);
            llist.display();

        }
    }
}
