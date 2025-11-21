using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Thread_even_odd
{   
    public class SharingSameObject
    {
        int count = 0;
        Object lockthread = new Object();
        public void Increment()
        {
            
             lock(lockthread){
                for (int i = 0; i < 100; i++)
                {
                    count++;
                    Thread.Sleep(1000);
                    Console.WriteLine(count);
                }
            }
        }
    }

    
}
