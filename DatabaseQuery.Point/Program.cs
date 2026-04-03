using DatabaseQuery.Linq.logicLinq;
using System;
using System.IO.Pipes;
using System.Threading.Channels;
using DatabaseQuery.Linq;



namespace DatabaseQuery.Point
{
    class Program
    {
        public static void Main(string[] args)
        {
            BasicLinq person = new BasicLinq("Rochinel", 22);
            person.Information();

        }
    }
}
