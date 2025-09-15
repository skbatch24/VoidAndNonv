using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoidAndNonv
{
    /*
     * According to method return type methods are classified into 2 types:
     * 1)Void Method.
     * 2)Non Void Method.
     * 
     * Void Method:
     * A method which is not returing any value according to its 
     * functionality is called as void method.
     * void method return type should be void.
     * 
     * When we will go for  void method?
     * According to the requirement if the method doesnot require 
     * to return any value we will go for void method.
     * 
     * Non void Method:
     * A method which is returing some value is called as non void
     * method.
     * 
     * when  we will go for non void method.
     * According to method functionality if it requires to return some 
     * value we will go for non void method.
     * The return type of method will be depending on type of
     * the value which is returing by the method
     * If the method requires to return numerical value then method
     * return type can be any one of the numerical data type
     * like int,long....
     * If the method is returning value is floating value then method
     * return type can be float,double,decimal.
     * 
     */
    class myclass
    {
        internal void Add(int a,int b) 
        {
            int c=a + b;
            Console.WriteLine("sum is "+c);

         }
        internal int  Sum(int a,int b)
        {
            int result=a+b; ;
            return result;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter first num");
            int x=int.Parse(Console.ReadLine());
            Console.WriteLine("Enter second number");
            int y=int.Parse(Console.ReadLine());
            myclass obj= new myclass();
            obj.Add(x,y);
           int res= obj.Sum(x,y);
            Console.WriteLine("Addition is "+res);
        }
    }
}
