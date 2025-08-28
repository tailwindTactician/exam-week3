List<int> list = new List<int>() { 1, 0, 5, -4, 5, 10, -80, 24, 0, -4, 100, 24, 45, 6, -1 };
var a = list.Max();
System.Console.WriteLine(a);
for (int i = 0; i < list.Count; i++)
{
    for (int j = list.Count - 1; j > i; j--) 
    {
        if (list[i] == list[j])
        {
            list.RemoveAt(j);
        }
    }
}
foreach (var item in list)
{
    System.Console.Write(item + " ");
}
System.Console.WriteLine();
list.Sort();
foreach (var item in list)
{
    System.Console.Write(item + " ");
}
System.Console.WriteLine();
for (int i = 0; i < list.Count; i++)
{
    if (list[i] < 0)
    {
        list[i] = 0;
    }
}
foreach (var item in list)
{
    System.Console.Write(item + " ");
}

