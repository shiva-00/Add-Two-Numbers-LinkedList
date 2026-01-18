using System;
using System.IO.Pipelines;
using List_1;
using List_2;
using Program;
using System.Linq;
using Nodes;
using System.Security.Cryptography.X509Certificates;

namespace Solution
{
    
    class Main_Solution
    {
        public Node? Head;

        public void Reverse( Node? node, ref string result)
        {
            if (node == null)
            {
                return;
            }
            Reverse(node.Next,ref result);
            result += node.Data.ToString();
        }
        public void Add_List(Singly_Linked_List_1 List1, Singly_Linked_List_2 List2)
        {
            Head =null;
            string s1 ="";
            string s2 ="";

            Reverse(List1.Head, ref s1);
            Reverse(List2.Head, ref s2);
            long num1 = Convert.ToInt64(s1);
            long num2 = Convert.ToInt64(s2);

            long Sum = num1 + num2;

            string Res = Sum.ToString();


            int digit;
            foreach (char ch in Res)
            {
                digit = ch -'0';
                AddLast(digit);

            }
        }

            public void AddLast(int Data)
            {
                Node Newnode = new Node(Data);

                if (Head == null)
                {
                    Head = Newnode;
                    return;
                }
                Node? Temp = Head;
                while(Temp.Next != null)
                {
                    Temp = Temp.Next;
                }
                Temp.Next =  Newnode;
            }
            public void Display()
            {
                int count =0;
                Node? Temp = Head;
                while (Temp !=  null)
                {
                    count +=1;
                    Console.Write($"{Temp.Data} -> ");
                    Temp = Temp.Next;
                }
                Console.WriteLine("Null");
                Console.WriteLine("\n");
            }

        }
    
    }

