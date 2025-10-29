namespace fattorialeDecrescente
{
    internal class Program
    {
        static int Fattoriale(int n)
        {
            int F = 1;

            for (int i = 1; i <= n; i++)
            {

                F = F * i;

            }

            Console.WriteLine("Il fattoriale del numero inserito è " + F);
            return F;

        }
        static int somma(int n)
        {
            int s = 0;
            for(int i = n; i >= 1; i--)
            {
                s = s + Fattoriale(i);
            }

            return s;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Dimmi un numero");
            int n = Convert.ToInt32(Console.ReadLine());
            Fattoriale(n);
            Console.WriteLine("la somma e:" + somma(n));
        }
    }
}
