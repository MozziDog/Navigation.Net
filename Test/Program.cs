using System.Linq;
using Navigation.Net.Test;

namespace Navigation.Net
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var tests = new ITest[]
            {
                new TestBasic(),
                new TestWithLink(),
            };

            bool print = args.Contains("--print");
            foreach(var t in tests)
            {
                t.Run(print);
            }
        }
    }
}
