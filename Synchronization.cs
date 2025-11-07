using System;
using System.Threading;

//public class HelloWorld
//{
//    class Program
//    {
//        static int sharedCounter = 0;
//        static string sharedname = "";
//        static object lockObject = new object();


//        static void Main()
//        {
//            // Create two threads that increment a shared counter
//            Thread t1 = new Thread(() => IncrementCounter("zeyad"));
//            Thread t2 = new Thread(() => IncrementCounter("zed2"));


//            t1.Start();
//            t2.Start();


//            // Wait for both threads to complete
//            t1.Join();
//            t2.Join();


//            Console.WriteLine("Final Counter Value: " + sharedname + " " + sharedCounter);
//            Console.ReadKey();
//        }


//        static void IncrementCounter(string name)
//        {
//            for (int i = 0; i < 100; i++)
//            {
//                // Use lock to synchronize access to the shared counter
//                lock (lockObject)
//                {
                  
//                   sharedname = name;
//                    sharedCounter++;
//                    Console.WriteLine(" Value: " + sharedname + " " + sharedCounter);
//                }
//            }
//        }
//    }
//}