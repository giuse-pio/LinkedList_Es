using System.Security.Cryptography;

namespace LinkedList_Es
{

    internal class Program
    {
        static void Main(string[] args)
        {

            LinkedList<int> linkedList = new LinkedList<int>();
            int a;
            Random random = new Random();
            for (int i = 0; i < 20; i++)
            {
                a = random.Next(1, 20);
                linkedList.AddLast(a);
            }
            Console.WriteLine("Linked List:");
            foreach (int item in linkedList)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("inserisci un numero da cercare");
             int numberToSearch = int.Parse(Console.ReadLine());
             foreach (int item in linkedList)
             {
                 if (linkedList.Contains(numberToSearch))
                 {
                     Console.WriteLine("il numero è presente nella lista");
                     return;
                 }
                 else
                 {
                     Console.WriteLine("il numero non è presente nella lista.");
                     return;
                 }
             }
           /* Console.WriteLine();
            ItemLinkedList head = new ItemLinkedList()
            {
                valore = 10
            };
            head.next = new ItemLinkedList()
            {
                valore = 11
            };
            Console.WriteLine();
            foreach(var item in linkedList)
            {
                if (linkedList.Contains(head.valore))
                {
                    Console.WriteLine("valore presente");
                    return;
                }
            }*/
        }
    }
}
