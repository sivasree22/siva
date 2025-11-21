using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Thread_even_odd;
//EvenOdd eo = new EvenOdd();

//Thread t = new Thread(eo.Even);
//Thread t2 = new Thread(eo.Odd); ====> EvenOdd.cs

//t.Start();
//t2.Start();

SharingSameObject s = new SharingSameObject();
Thread t = new Thread(s.Increment);
t.Start();

Thread t1 = new Thread(s.Increment);
t1.Start();