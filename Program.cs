namespace ConsoleApp15
{
    internal class Program
    {
        static void Main()
        {
           //hanoi(4,from:'A',to'C',aux'B');

            void hanoi(int n,char form,char to, char aux)
            {
                if(n == 1)
                {
                    Console.WriteLine($"移動圓盤{n}從 {form} 到 {to}");
                    return;
                }
                //1
                hanoi(n - 1, form: form, to: aux, aux: to);

                //2
                Console.WriteLine($"移動圓盤{n}從 {form} 到 {to}");

                //3
                hanoi(n - 1, form: aux, to: to, aux: form);
            }
        }
    }
}
