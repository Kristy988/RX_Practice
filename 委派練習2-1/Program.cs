using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 委派練習2_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //建立一個List<int>
            //製作一個select函數，並使用yield return 回傳結果
            //將結果在外層使用 foreach 把內容給接起來

            List<intCLS> list = new List<intCLS>() { new intCLS(1), new intCLS(2), new intCLS(3), new intCLS(4), new intCLS(5) };
            DoubleValue(list).ToList();
            //IEnumerable<intCLS> list2 = DoubleValue(list).ToList();
            //foreach (intCLS CLS in list2)
            //{
            //    CLS.value += 5;
            //}

            //foreach (intCLS CLS in list2)
            //{
            //    Console.WriteLine(CLS.value);
            //}

            Console.ReadKey();
        }
        public static IEnumerable<intCLS> DoubleValue(IEnumerable<intCLS> collection)
        {
            foreach (intCLS i in collection)
            {
                i.value = i.value * 2;
                yield return i;
            }
        }
    }
}
