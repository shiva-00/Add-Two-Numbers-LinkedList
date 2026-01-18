using System;
using Nodes; 
namespace List_1
{
class Singly_Linked_List_1
{
    public Node? Head;

    public void AddLast(int Data)
    {
        Node Newnode = new Nodes.Node(Data);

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


    public void AddFirst(int Data)
    {
        Node Newnode = new Node(Data);
        Newnode.Next= Head;
        Head = Newnode;
    }

    public void AddAtPosition(int Data, int Position)
    {
        
        Node Newnode = new Node(Data);
        Node? Temp = Head;
        Node? Tail = null;
        int Count =0;
        while (Temp != null)
        {
            Count +=1; 
            Temp = Temp.Next;                                                            
        }
        Temp  = Head;
        if (Position==1)
        {
            AddFirst(Data);
            return;
        }
        if (Position ==  Count+1)
        {
            AddLast(Data);
            return;
        }
        for (int i=1;i<=Count;i++)
        {                  
            if(i == Position-1)
            {
                Tail = Temp!.Next;
                Temp.Next = Newnode;
                Newnode.Next =  Tail;
                break;
            }
            Temp = Temp!.Next;            
        }
        if (Position > Count)
        {
            Console.WriteLine("Not enough Nods to add. Please Recheck Your Input.");
            return;
        }
        if (Position <=0)
        {
            Console.WriteLine("Position should be atleast 1.");
        }
        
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