namespace Thread_even_odd
{
    public class EvenOdd
    {
        public void Even()
        {
            for(int i=0; i <= 10; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine("Even");
                    Console.WriteLine(i);
                    Thread.Sleep(500);
                }
            }
        }

        public void Odd()
        {
            for (int i = 0; i <= 10; i++)
            {
                if (i % 2 != 0)
                {
                    Console.WriteLine("Odd");
                    Console.WriteLine(i);
                    Thread.Sleep(1000);
                }
            }
        }
    }
}