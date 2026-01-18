using System;
using List_1;
using List_2;
using Solution;

namespace Program
{
class Program
{
    public static void Main()
    {
        Singly_Linked_List_1 list1 = new Singly_Linked_List_1();
        Singly_Linked_List_2 list2 = new Singly_Linked_List_2();
        Main_Solution Sol = new Main_Solution();


        list1.AddLast(1);
        list1.AddLast(2);
        list1.AddLast(3);
        

        list1.Display();

        //list.AddFirst(50);
        //list.Display();

        //list.AddAtPosition(60,2);

        list2.AddLast(4);
        list2.AddLast(5);
        list2.AddLast(6);
        
        list2.Display();
        Sol.Add_List(list1,list2);
        Sol.Display();
       
    }
}
}