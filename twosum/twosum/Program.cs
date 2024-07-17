using System.Linq;
using System.Net.WebSockets;

namespace twosum
{
  internal class Program
  {

    public static int EXIT_CODE = 666;
    public delegate int[] exe1(int[] nums, int x);
    public delegate int[] exe2(int[] nums, int x,string v);
    static void Main(string[] args)
    {
      
      int opt=0;
      while (opt!= EXIT_CODE)
      {
        displayProblems();
        var input = Console.ReadLine();
        int.TryParse(input, out opt );
        switch (opt)
        {
          case 1:
            Console.Clear();
            var nums = new int[] { 2, 7, 11, 15 };
            var target = 9;
            var res=twosum(nums, target);
            foreach (var item in res)
            {
              Console.Write($"{item} ");
            }
            Console.ReadKey(); 
            break;
          case 2:
            Console.Clear();
            var str =  "]";
            var r1 = IsValid(str);
            Console.Write($"isValid: {r1.ToString()} ");
            Console.ReadKey();
            break;
          case 3:
            Console.Clear();
            var arr1 = new int[] {3, 1, 5, 4, 2, 6 };
            var r2 = ArrayPairSum(arr1);
            Console.Write($"ArrayPairSum: {r2} ");
            Console.ReadKey();
            break;
          case 4:
            Console.Clear();
            var list = new List<int> { 3, 1, 5, 4, 2, 6 };
            var r3 = SortList(list);
            Console.Write($"SortList: {r3} ");
            Console.ReadKey();
            break;
          default:
            break;
        }
      }

      Console.Write("Ciao Ragazzi!");
    }

    public static List<int> SortList(List<int> unsortedList)
    {
      for (int i = 0; i < unsortedList.Count; i++)
      {
        int current = i;
        // gets the smallest element and inserts at current index 
        while (current > 0 && unsortedList[current] < unsortedList[current - 1])
        {
          int temp = unsortedList[current];
          // swaps current smaller element with the element before it
          unsortedList[current] = unsortedList[current - 1];
          unsortedList[current - 1] = temp;
          current--;
        }
      }
      return unsortedList;
    }



    public static int ArrayPairSum(int[] nums)
    {
      Array.Sort<int>(nums);
      int res = 0;
      //return nums.Where((c, i) => i % 2 == 0).Sum();
      for (int i = 0; i < nums.Length; i+=2)
      {
        res += nums[i];
      }
      return res;
    }

    public static bool IsValid(string s)
    {
      var keys= new Dictionary<char, char>{
            { '(', ')' }, { '[', ']' }, { '{', '}' }
        };
      Stack<char> stack = new ();
      foreach (var item in s)
      {
        if (keys.ContainsKey( item))
        {
          stack.Push(item);
        }
        else 
        {
          if (stack.Count == 0 || keys[stack.Pop()] != item)
          {
            return false; 
          }
        }
      }

      return stack.Count==0;
    }

    public static void displayProblems()
    {
      Console.Clear();
      List<string> problemsList = new () {
        "Two Sum", 
        "Valid Parentheses", 
        "Array Partition" ,
        "Sort List"
      };
      Console.WriteLine("Choose which problem execute.\n");
      for (int i = 0; i < problemsList.Count; i++)
      {
        Console.WriteLine($"{i+1}. {problemsList[i]} ");
      }

      Console.WriteLine($"{EXIT_CODE}. Quit\n");
      Console.Write("=> ");
    }

    public static int[] twosum(int[] nums,int target)
    {
      var seen=new Dictionary<int, int>();
      for (int i = 0; i < nums.Length; i++)
      {
        var rest = target - nums[i];
        if (seen.ContainsKey(rest))
        {
          return new int[] { seen[rest], i };
        }
        seen[nums[i]] =i; 
      }

      return  Array.Empty<int>() ;
    }

    public int Ping(int t)
    {
      var myQ = new Queue<int>();
      myQ.Enqueue(t);
      while (myQ.Count>0 && myQ.Peek() < t-3000)
      {
        myQ.Dequeue();
      }
      return myQ.Count();
    }
  }

}