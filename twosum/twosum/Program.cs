using System;
using System.Linq;
using System.Net.WebSockets;

namespace twosum
{
  internal class Program
  {

    public static int EXIT_CODE = 666;
    public delegate int[] exe1(int[] nums, int x);
    public delegate int[] exe2(int[] nums, int x, string v);

    static void Main(string[] args)
    {

      int opt = 0;
      while (opt != EXIT_CODE)
      {
        displayProblems();
        var input = Console.ReadLine();
        int.TryParse(input, out opt);
        switch (opt)
        {
          case 1:
            Console.Clear();
            var nums = new int[] { 3, 2, 4 };//{ 2, 7, 11, 15 };
            var target = 6;
            var res = twosum2(nums, target);
            foreach (var item in res)
            {
              Console.Write($"{item} ");
            }
            Console.ReadKey();
            break;
          case 2:
            Console.Clear();
            var str = "]";
            var r1 = IsValid(str);
            Console.Write($"isValid: {r1.ToString()} ");
            Console.ReadKey();
            break;
          case 3:
            Console.Clear();
            var arr1 = new int[] { 3, 1, 5, 4, 2, 6 };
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
          case 5:
            Console.Clear();
            List<List<int>> L2 = new List<List<int>>() {
              new List<int> {1,3,1 },
              new List<int> {1,5,1 },
              new List<int> {4,2,1 },
            };
            var r4 = MinPathSum(L2);
            Console.Write($"MinPathSum: {r4} ");
            Console.ReadKey();
            break;
          case 6:
            Console.Clear();
            string input2 = "GGLLGG";
            var r5 = IsRobotBounded(input2);
            Console.Write($"MinPathSum: {r5} ");
            Console.ReadKey();
            break;
          case 7:
            Console.Clear();
            string input3 = "abcabcbb";
            //string input3 = "abcdbea";
            var r6 = LengthOfLongestSubstring(input3);
            Console.Write($"LengthOfLongestSubstring: {r6} ");
            Console.ReadKey();
            break;
          case 8:
            Console.Clear();
            var in4 = new List<int> { 1, 2, 3, 7, 4, 1 };
            int k = 3;
            var r7 = SubarraySumFixed(in4, k);
            Console.Write($"LengthOfLongestSubstring: {r7} ");
            Console.ReadKey();
            break;
          case 9:
            Console.Clear();
            var in5 = "A man, a plan, a canal: Panama";
            var r8 = isPalindrome(in5);
            Console.Write($"isPalindrome: {r8} ");
            Console.ReadKey();
            break;
          case 10:
            Console.Clear();
            var in6 = new int[] { -1, 1, -6, 4, 5, -6, 1, 4, 1 };//{1, 1, 2, 2, 2, 3};
            var r10 = FrequencySort2(in6);
            Console.Write($"FrequencySort: {r10} ");
            Console.ReadKey();
            break;
          case 11:
            Console.Clear();
            var in11 = new int[] { 0, 0, 1, 1, 1, 2, 2, 3, 3, 4 };
            var r11 = RemoveDuplicates(in11);
            Console.Write($"RemoveDuplicates: {r11} ");
            Console.ReadKey();
            break;
          case 12:
            Console.Clear();
            var in12 = new List<int> { 1, 0, 2, 0, 0, 7 };
            MoveZeros(in12);
            Console.Write($"MoveZeros: ");
            in12.ForEach(x => Console.Write(x));
            Console.ReadKey();
            break;
          case 13:
            Console.Clear();
            var in13 = new List<int> { 10, 20 };
            var rs13 = BinarySearch(in13, 20);
            Console.Write($"BinarySearch:{rs13} ");

            Console.ReadKey();
            break;
          case 14:
            Console.Clear();
            var in14 = new List<bool> { false, false, true, true, true };
            var rs14 = FindBoundary(in14);
            Console.Write($"BinarySearch:{rs14} ");

            Console.ReadKey();
            break;
          case 15:
            Console.Clear();
            int in15 = 2;
            var rs15 = Fib2(in15);
            Console.Write($"Fibonacci:{rs15} ");

            Console.ReadKey();
            break;
          case 16:
            Console.Clear();
            //https://leetcode.com/problems/palindrome-number/description/
            int in16 = -121;
            var rs16 = isNumericPalindrome(in16);
            Console.Write($"isNumericPalindrome:{rs16} ");

            Console.ReadKey();
            break;
          case 17:  //leetcode 242. Valid Anagram
            Console.Clear();
            string s = "anagram";
            string t = "nagaram";
            var rs17 = IsAnagram(s, t);
            Console.Write($"isAnagram:{rs17} ");

            Console.ReadKey();
            break;
          default:
            break;
        }
      }

      Console.Write("Ciao Ragazzi!");
    }

    public static bool IsAnagram(string s, string t)
    {
      //var charCounter = new int[26];
      if (s.Length != t.Length)
        return false;

      //for (int i = 0; i < s.Length; i++)
      //{
      //  charCounter[s[i] - 'a']++;
      //  charCounter[t[i] - 'a']--;
      //}

      //return !charCounter.Any(x => x > 0);
      Dictionary<char, int> map = new Dictionary<char, int>();
      for (int i = 0; i < s.Length; i++)
      {
        map.TryAdd(s[i], 0);
        map.TryAdd(t[i], 0);

        map[s[i]]++;
        map[t[i]]--;
      }
      return !map.Values.Any(x=>x!=0) ;
    }

    Dictionary<int, int> memo = new();
    public int Fib(int n)
    {
      if (n <= 1) return n;
      if (memo.TryGetValue(n, out int ret))
        return ret;
      else
        memo[n] = Fib(n - 1) + Fib(n - 2);
      return memo[n];
    }

    public static int Fib2(int n)
    {
      if (n <= 1) return n;
      int[] dp = new int[n + 1];
      dp[0] = 0;
      dp[1] = 1;
      for (int i = 2; i < dp.Length; i++)
      {
        dp[i] = dp[i - 2] + dp[i - 1];
      }

      return dp[n];
    }


    public static int FindBoundary(List<bool> arr)
    {
      int left = 0;
      int right = arr.Count - 1;
      int boundaryIndex = -1;
      while (left <= right)
      {
        int mid = (left + right) / 2;
        if (arr[mid])
        {
          boundaryIndex = mid;
          right = mid - 1;
        }
        else
        {
          left = mid + 1;
        }
      }
      return boundaryIndex;
    }

    public static int BinarySearch(List<int> arr, int target)
    {
      var l = 0;
      var r = arr.Count() - 1;

      while (l <= r)
      {
        var mid = l + (r - l) / 2;
        if (arr[mid] == target) return mid;
        if (arr[mid] < target)
        {
          l = mid + 1;
        }
        else
        {
          r = mid - 1;
        }
      }
      return -1;
    }

    public static void MoveZeros(List<int> nums)
    {
      int slow = 0;
      for (int fast = 0; fast < nums.Count; fast++)
      {
        if (nums[fast] != 0)
        {
          int swap = nums[slow];
          nums[slow] = nums[fast];
          nums[fast] = swap;
          slow++;
        }
      }
    }

    public static int RemoveDuplicates(int[] nums)
    {
      int low = 0;
      for (int i = 0; i < nums.Length; i++)
      {
        if (nums[low] != nums[i])
        {
          low++;
          nums[low] = nums[i];
        }
      }
      return low + 1;
    }

    public static int[] FrequencySort2(int[] nums) =>
       nums.GroupBy(v => v)
           .OrderBy(g => g.Count()).ThenByDescending(g => g.Key)
           .SelectMany(g => g).ToArray();

    public static int[] FrequencySort(int[] nums)
    {
      List<int> res = new();
      var dic = nums.GroupBy(x => x)
        .Select(g => new { Letter = g.Key, Count = g.Count() })
        .OrderBy(x => x.Count)
        .ThenByDescending(x => x.Letter);
      foreach (var item in dic)
      {
        for (int i = 0; i < item.Count; i++)
        {
          res.Add(item.Letter);
        }
      }
      return res.ToArray();
    }

    public static bool isPalindrome(String s)
    {
      int l = 0, r = s.Length - 1;
      while (l < r)
      {
        while (l < r && !Char.IsLetterOrDigit(s[l])) l++;
        while (l < r && !Char.IsLetterOrDigit(s[r])) r--;
        if (Char.ToLower(s[l]) != Char.ToLower(s[r])) return false;
        l++;
        r--;
      }
      return true;
    }


    public static bool isNumericPalindrome(int x)
    {
      var s = x.ToString();
      int l = 0, r = s.Length - 1;
      if (s.Length == 1) return true;
      while (l < r)
      {
        if (s[l] == s[r])
        {
          l++;
          r--;
        }
        else
        {
          return false;
        }
        if (l == r)
        {
          return true;
        }
      }
      return true;
    }


    public int[] TwoSum(int[] arr, int target)
    {
      // https://leetcode.com/problems/two-sum-ii-input-array-is-sorted/
      int l = 0;
      int r = arr.Length - 1;
      while (l < r)
      {
        if (arr[l] + arr[r] > target) r--;
        if (arr[l] + arr[r] < target) l++;
        if (arr[l] + arr[r] == target) break;
      }
      return new int[] { l + 1, r + 1 };
    }

    public static int SubarraySumFixed(List<int> nums, int k)
    {
      int left = 0, right = 0, maxSum = 0, sum = 0;
      while (right < nums.Count() - k)
      {
        sum = 0;
        sum += nums[right] + nums[right + 1] + nums[right + 2];
        maxSum = Math.Max(maxSum, sum);
        right++;
      }
      return maxSum;
    }

    public static int LengthOfLongestSubstring3(string s)
    {
      Dictionary<char, int> dict = new Dictionary<char, int>();
      int max = 0;

      for (int i = 0; i < s.Length; i++)
      {
        char c = s[i];
        if (!dict.ContainsKey(c))
        {
          dict.Add(c, i);
          max = Math.Max(dict.Count, max);
        }
        else
        {
          i = dict[c];
          dict.Clear();
        }
      }
      return max;
    }

    public static int LengthOfLongestSubstring2(string s)
    {
      var charSet = new HashSet<char>();
      int left = 0, right = 0, maxLength = 0;
      while (right < s.Length)
      {
        if (!charSet.Contains(s[right]))
        {
          charSet.Add(s[right]);
          right++;
          maxLength = Math.Max(maxLength, charSet.Count);
        }
        else
        {
          charSet.Remove(s[left]);
          left++;
        }
      }
      return maxLength;
    }

    public static int LengthOfLongestSubstring(string s)
    {
      Dictionary<char, int> window = new();
      int longest = 0;
      int left = 0;
      for (int right = 0; right < s.Length; ++right)
      {
        var c = s[right];
        if (window.ContainsKey(c))
        {
          window[c]++;
        }
        else
        {
          window.Add(c, 1);
        }
        while (window[c] > 1)
        {
          window[s[left]]--;
          if (window[s[left]] == 0)
          {
            window.Remove(s[left]);
          }
          left++;
        }
        longest = Math.Max(longest, right - left + 1);
      }
      return longest;
    }
    public static bool IsRobotBounded(string instructions)
    {
      int x = 0, y = 0, dirX = 0, dirY = 1;

      foreach (var letter in instructions)
      {
        switch (letter)
        {
          case 'G':
            x += dirX;
            y += dirY;
            break;
          case 'L':
            (dirX, dirY) = (-1 * dirY, dirX);
            break;
          default:
            (dirX, dirY) = (dirY, -1 * dirX);
            break;
        }
      }

      return (x, y) == (0, 0) || (dirX, dirY) != (0, 1);
    }

    public static int MinPathSum(List<List<int>> grid)
    {
      int m = grid.Count();
      int n = grid[0].Count();
      int[,] mdArr1 = new int[m + 1, n + 1];
      mdArr1[0, 0] = grid[0][0];
      for (int c = 1; c < n; c++)
      {
        mdArr1[0, c] = mdArr1[0, c - 1] + grid[0][c];
      }

      for (int r = 1; r < m; r++)
      {
        mdArr1[r, 0] = mdArr1[r - 1, 0] + grid[r][0];
      }

      for (int i = 1; i < m; i++)
      {
        for (int j = 1; j < n; j++)
        {
          mdArr1[i, j] = Math.Min(mdArr1[i, j - 1], mdArr1[i - 1, j]) + grid[i][j];
        }
      }

      return mdArr1[m - 1, n - 1];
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
      for (int i = 0; i < nums.Length; i += 2)
      {
        res += nums[i];
      }
      return res;
    }

    public static bool IsValid(string s)
    {
      var keys = new Dictionary<char, char>{
            { '(', ')' }, { '[', ']' }, { '{', '}' }
        };
      Stack<char> stack = new();
      foreach (var item in s)
      {
        if (keys.ContainsKey(item))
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

      return stack.Count == 0;
    }

    public static void displayProblems()
    {
      Console.Clear();
      List<string> problemsList = new() {
        "Two Sum",
        "Valid Parentheses",
        "Array Partition" ,
        "Sort List",
        "Min Path Sum",
        "Robot Bounded In Circle",
        "Longest Substring Without Repeating Characters",
        "SubarraySumFixed",
        "Valid Palindrome",
        "Sort Array by Increasing Frequency",
        "Remove Duplicates from Sorted Array",
        "MoveZeros",
        "BinarySearch",
        "FindBoundary",
        "Fibonacci",
        "Palindrome Number",
        "leetcode 242. Valid Anagram"
      };
      Console.WriteLine("Choose which problem execute.\n");
      for (int i = 0; i < problemsList.Count; i++)
      {
        Console.WriteLine($"{i + 1}. {problemsList[i]} ");
      }

      Console.WriteLine($"{EXIT_CODE}. Quit\n");
      Console.Write("=> ");
    }

    public static int[] twosum(int[] nums, int target)
    {
      var seen = new Dictionary<int, int>();
      for (int i = 0; i < nums.Length; i++)
      {
        var rest = target - nums[i];
        if (seen.ContainsKey(rest))
        {
          return new int[] { seen[rest], i };
        }
        seen[nums[i]] = i;
      }

      return Array.Empty<int>();
    }

    public static int[] twosum2(int[] nums, int target)
    {

      for (int i = 0; i < nums.Length; i++)
      {
        var rest = target - nums[i];
        var comp = Array.IndexOf(nums, rest);
        if (comp != -1 && comp != i)
          return new int[] { i, comp };

      }

      return Array.Empty<int>();
    }

    public int Ping(int t)
    {
      var myQ = new Queue<int>();
      myQ.Enqueue(t);
      while (myQ.Count > 0 && myQ.Peek() < t - 3000)
      {
        myQ.Dequeue();
      }
      return myQ.Count();
    }
  }

}