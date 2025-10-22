namespace leecode3274
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
public class Solution
{
    public bool CheckTwoChessboards(string coordinate1, string coordinate2)
    {
        int c1 = (int)coordinate1[0] + (coordinate1[1] - '0');
        int c2 = (int)coordinate2[0] + (coordinate2[1] - '0');
        return c1 % 2 == c2 % 2;
    }
}