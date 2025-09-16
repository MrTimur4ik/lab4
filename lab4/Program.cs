


    
Console.WriteLine("Введите 1 для while или 2 для for");
int vibor = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Введите число n больше 1");
int kon = Convert.ToInt32(Console.ReadLine());

if (vibor == 1)
{

    int i = 1;

    int sum = 0;

    while (i <= kon)
    {

        int schet = i * 10 + 1;
        sum += schet;
        i++;


    }
    Console.WriteLine(sum);

}

if (vibor == 2)
{

    int sum = 0;

    for (int i = 1; i <= kon; i++)
    {

        int schet = i * 10 + 1;
        sum += schet;

    }
    Console.WriteLine(sum);
}