using System;
using System.Collections.Generic;
using System.Text;
using static Generic_Collection.LinkedList;

namespace Generic_Collection
{
    internal class LinkedListExample
    {
        public class Node
        {
            public int Data;
            public Node Next;
            public Node(int data) 
            {
                this.Data = data;
                this.Next = null;
            }

        }
        private Node Head;

        public void InsertAtEnd(int data)
        {
            Node newNode = new Node(data);
            if(Head == null)
            {
                Head = newNode;
                return;
            }
            Node temp = Head;

            while(temp.Next != null)
            {
                temp = temp.Next;
            }
            temp.Next = newNode;
        }

        public void InsertAtBeginning(int data)
        {
            Node newNode = new Node(data);
            newNode.Next = Head;

            Head = newNode;
        }

        public void Delete(int key)
        {
            if (Head == null)
            {
                Console.WriteLine("List is empty");
                return;
            }
            Node temp = Head;
            while (temp.Next != null && temp.Data != key)
            {
                temp = temp.Next;
            }

            if (temp.Next == null)
            {
                Console.WriteLine("Value not found");
            }
            else
            {
                temp.Next = temp.Next.Next;
            }
        }

        public void Display()
        {
            Node temp = Head;
            while (temp.Next != null)
            {
                Console.Write(temp.Data + " --> ");
                temp = temp.Next;
            } 

            Console.WriteLine("null");
        }

        public static void Main(string[] args)
        {
            LinkedListExample ex = new LinkedListExample();

            ex.InsertAtEnd(10);
            ex.InsertAtEnd(20);
            ex.InsertAtEnd(30);
            ex.InsertAtEnd(40);

            ex.Display();

            ex.InsertAtBeginning(5);

            ex.Delete(10);

            ex.Display();
        }
    }
}
