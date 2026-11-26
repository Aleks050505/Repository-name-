

int[] chests = { 10, 50, 0, 120, 35, 5 }; 
int total_amout = 0;
int max_amout = 0;

foreach (var chest in chests)
{
    total_amout += chest;
    
    if (max_amout < chest)
    {
        max_amout = chest;
    }
}
Console.WriteLine(total_amout);
Console.WriteLine(max_amout);