using System;
using List_1;
using List_2;
using Program;

namespace Solution
{
    class Main_Solution
    {
        
        public void Get_Length(Singly_Linked_List_1 List1, Singly_Linked_List_2 List2)
        {
            Stack<int> stack = new Stack<int>();
            List_1.Node? Temp1 = List1.Head;
            int Count1  = 0;

            while (Temp1!= null)
            {
                Count1+=1;
                Temp1 = Temp1.Next;
            }
            Temp1 = List1.Head;
            List_2.Node? Temp2 =  List2.Head;
            int Count2 =0;
            while (Temp2!= null)
            {
                Count2+=1;
                Temp2 = Temp2.Next;
            }
            Temp2 = List2.Head;

            string s1 ="";
            string s2 ="";
            for (int i=0;i<Count1;i++)
            {
                while (Temp1 != null)
                {
                    stack.Push(Temp1.Data);
                    Temp1 = Temp1.Next;

                }
                s1 += stack.Pop().ToString();

            }
            stack.Clear();
            Console.WriteLine($"{s1}");
            for (int i=0;i<Count2;i++)
            {
                while (Temp2 != null)
                {
                    stack.Push(Temp2.Data);
                    Temp2 = Temp2.Next;

                }
                s2 += stack.Pop().ToString();

            }
            Console.WriteLine($"{s2}");
            int num1 = Convert.ToInt32(s1);
            int num2 = Convert.ToInt32(s2);

            int result = num1+num2;
            Console.WriteLine(result);
        }
  
    }
}