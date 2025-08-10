int[] mas = { 5, 3, 2, 6, 8 }; 
for (int i = 0; i < mas.Length; i++) 
{
    for (int j = 0; j < mas.Length - 1; j++) 
    {
        if (mas[j] > mas[j + 1]) 
        {
            int x = mas[j]; 
            mas[j] = mas[j + 1];
            mas[j + 1] = x;
        }
    }
}
foreach (var i in mas)
{
    Console.WriteLine(i);
}