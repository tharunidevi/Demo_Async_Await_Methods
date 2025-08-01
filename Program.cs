using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Async_Await_Methods
{
    internal class Program
    {
        // non blocking execution
        //Non -Blocking execution
        //Prallel task 
        //Efficient reosurce management 
        //Improved performance
        //Why we should use task as compared to thread/threadpool
        // Task simplifies code using async and await
        // it automatically cpaures exception
        // Beter scalibiltiy in async enviornments
        // It easier to combine, chain or cancel task
        // While ordering apizza (a Task) ... When pizza is done ( You await it)
        static async Task Main(string[] args)
        {
            Console.WriteLine("Async and await methods..!");
            Console.WriteLine("Fetch student data");
            string result = await FetchStudentDataAsync();
            Console.WriteLine(result);
            Console.WriteLine("Process completed...");
        }
        static async Task<string> FetchStudentDataAsync()
        {
            // Simulate a delay to mimic an asynchronous operation
            await Task.Delay(2000);
            return "Student data fetched successfully!";
        }
    }
}
