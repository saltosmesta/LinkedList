namespace LinkedList;

static public class ListExtension
{
    static public void Print(this LinkedList<int> list)
    {
        foreach (var item in list)
        {
            Console.Write(item + " ");
        }

        Console.WriteLine();
    }
    static public void Count(this LinkedList<int> list)
    {
        Console.WriteLine(list.Count);
        Console.WriteLine("Fedya ya tebya lyublyu :****");
    }
}