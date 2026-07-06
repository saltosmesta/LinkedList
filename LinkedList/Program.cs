using System.Collections;

namespace LinkedList;

class Program
{
    static void Main(string[] args)
    {
        var list = new LinkedList.LinkedList<int>();
        Console.WriteLine("1 - Добавить число в конец списка \n2 - Удалить число \n" +
                                  "3 - Вставить число после определенного числа\n4 - Заменить число \n" +
                                  "5 - вывести длину списка \n6 - Вывести список\n<help> - инструкция\n" +
                                  "<exit> - выход");
        while (true)
        {
            var userinput = Console.ReadLine().Trim().ToLower();
            if (userinput == "exit")
                break;
            if (userinput == "help")
                Console.WriteLine("1 - Добавить число в конец списка \n2 - Удалить число \n" +
                                  "3 - Вставить число после определенного числа\n4 - Заменить число \n" +
                                  "5 - вывести длину списка \n6 - Вывести список\n<help> - инструкция\n" +
                                  "<exit> - выход");
            switch (userinput)
            {
                case "1":
                    Console.WriteLine("Введите число которое хотите вставить в конец списка");
                    var addInput = int.Parse(Console.ReadLine());
                    list.Add(addInput);
                    break;
                case "2":
                    Console.WriteLine("Введите число которое хотите удалить");
                    var deleteInput = int.Parse(Console.ReadLine());
                    list.Delete(deleteInput);
                    break;
                case "3":
                    Console.WriteLine("Введите после какого числа вы хотите вставить число");
                    var insertInput1 = int.Parse(Console.ReadLine());
                    Console.WriteLine("Введите число которое хотите вставить");
                    var insertInput2 = int.Parse(Console.ReadLine());
                    list.InsertAfter(insertInput1, insertInput2);
                    break;
                case "4":
                    Console.WriteLine("Введите какое число хотите поменять");
                    var replaceInput1 = int.Parse(Console.ReadLine());
                    Console.WriteLine("Введите на какое число хотите поменять");
                    var replaceInput2 = int.Parse(Console.ReadLine());
                    list.Replace(replaceInput1, replaceInput2);
                    break;
                case "5":
                    list.Count();
                    break;
                case "6":
                    list.Print();
                    break;
            }
        }
    }
}

public class LinkedList<T> : IEnumerable
{
    public Item<T> Head { get; private set; }
    public Item<T> Tail { get; private set; }
    public int Count { get; private set; }

    public LinkedList()
    {
        Head = null;
        Tail = null;
        Count = 0;
    }

    public LinkedList(T data)
    {
        var item = new Item<T>(data);
        SetHeadAndTail(data);
    }

    public void Add(T data)
    {
        if (Tail != null)
        {
            var item = new Item<T>(data);
            Tail.Next = item;
            Tail = item;
            Count++;
        }
        else
        {
            SetHeadAndTail(data);
            Count++;
        }
    }

    public void InsertAfter(T target, T data)
    {
        if (Head != null)
        {
            var current = Head;
            while (current != null)
            {
                if (current.Data.Equals(target))
                {
                    var item = new Item<T>(data);
                    item.Next = current.Next;
                    current.Next = item;
                    Count++;
                    return;
                }

                current = current.Next;
            }
        }
    }

    public Item<T> FindFirst(T data)
    {
        if (Head != null)
        {
            var current = Head;
            while (current != null)
            {
                if (current.Data.Equals(data))
                {
                    return current;
                }

                current = current.Next;
            }
        }

        throw new Exception("No item found");
    }


    public void Delete(T data)
    {
        if (Head.Data.Equals(data))
        {
            Head = Head.Next;
            Count--;
            return;
        }

        if (Head != null)
        {
            var current = Head.Next;
            var previous = Head;
            while (current != null)
            {
                if (current.Data.Equals(data))
                {
                    previous.Next = current.Next;
                    Count--;
                    return;
                }

                previous = current;
                current = current.Next;
            }
        }
    }

    public void Replace(T target, T data)
    {
        var current = Head;
        while (current != null)
        {
            if (current.Data.Equals(target))
            {
                current.Data = data;
                return;
            }

            current = current.Next;
        }
    }

    private void SetHeadAndTail(T data)
    {
        var item = new Item<T>(data);
        Head = item;
        Tail = item;
        Count = 0;
    }

    public IEnumerator GetEnumerator()
    {
        var current = Head;
        while (current != null)
        {
            yield return current;
            current = current.Next;
        }
    }
}