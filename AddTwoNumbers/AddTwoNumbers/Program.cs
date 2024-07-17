using System.Numerics;
using System.Text;

namespace AddTwoNumbers
{
  internal class Program
  {
    static void Main(string[] args)
    {
      //var n1 = new ListNode(9);
      //var n2 = new ListNode(9);
      //var n3 = new ListNode(9);
      //var n4 = new ListNode(9);
      //var n5 = new ListNode(9);
      //var n6 = new ListNode(9);
      //var n7 = new ListNode(9);
      //n2.next = n1;
      //n3.next = n2;
      //n4.next = n3;
      //n5.next = n4;
      //n6.next = n5;
      //n7.next = n6;

      //var m1 = new ListNode(9);
      //var m2 = new ListNode(9);
      //var m3 = new ListNode(9);
      //var m4 = new ListNode(9);
      //m2.next = m1;
      //m3.next = m2;
      //m4.next = m3;
      //var r1 = AddTwoNumbersM(n7, m4);
      //var r2 = AddTwoNumbersOK(n7, m4);
      //var n1 = new ListNode(0);
      //var m1 = new ListNode(1);
      //var r1 = AddTwoNumbersM(n1, m1);
      //var r2 = AddTwoNumbersOK(n1, m1);

      var n1 = new ListNode(9);
     

      var m1 = new ListNode(9);
      var m2 = new ListNode(9);
      var m3 = new ListNode(9);
      var m4 = new ListNode(9);
      var m5 = new ListNode(9);
      var m6 = new ListNode(9);
      var m7 = new ListNode(9);
      var m8 = new ListNode(9);
      var m9 = new ListNode(9);
      var m10 = new ListNode(1);
      m2.next = m1;
      m3.next = m2;
      m4.next = m3;
      m5.next = m4;
      m6.next = m5;
      m7.next = m6;
      m8.next = m7;
      m9.next = m8;
      m10.next = m9;
      
      var r1 = AddTwoNumbers2(n1, m10);
      var r2 = AddTwoNumbersOK(n1, m10);

      printList(r1);
      Console.WriteLine();
      printList(r2);
    }

    private static ListNode AddTwoNumbers2(ListNode n1, ListNode n2)
    {
      var carry = 0;
      ListNode firstNode = null;
      ListNode currentNode = null;
      while (n1.next!=null || n2.next!=null ||carry!=0)
      {
        var l1Data = n1 != null ? n1.val : 0;
        var l2Data = n2 != null ? n2.val : 0;

        var sum = l1Data + l2Data + carry;
        carry = sum % 10;

        var newNode = new ListNode(carry);
        if (firstNode == null)
        {
          firstNode = newNode;
          currentNode = newNode;
        }
        else
        {
          currentNode.next = newNode;
          currentNode = currentNode.next;
        }
        n1 = n1?.next;
        n2 = n2?.next;
      }
      return firstNode;
    }

    public static void printList(ListNode n)
    {
      ListNode tmp= n;
      while (true) {
        Console.Write(tmp.val.ToString()+' ');
        if (tmp.next !=null)
        {
          tmp= tmp.next;
        }
        else
        {
          break;
        }
      }
    }
    public static ListNode AddTwoNumbersOK(ListNode l1, ListNode l2)
    {
      int carry = 0;
      ListNode firstNode = null;
      ListNode currentNode = null;
      while (l1 != null || l2 != null || carry != 0)
      {
        var l1Data = l1 != null ? l1.val : 0;
        var l2Data = l2 != null ? l2.val : 0;

        var sum = l1Data + l2Data + carry;

        int remainder;
        var quotient = Math.DivRem(sum, 10, out remainder);
        carry = quotient;
        var newNode = new ListNode(remainder);
        if (firstNode == null)
        {
          firstNode = newNode;
          currentNode = newNode;
        }
        else
        {
          currentNode.next = newNode;
          currentNode = currentNode.next;
        }

        l1 = l1?.next;
        l2 = l2?.next;
      }
      return firstNode;
    }

    public static ListNode AddTwoNumbersM(ListNode l1, ListNode l2)
    {
      var r1 = GetNumericValue(l1);
      var r2 = GetNumericValue(l2);
      var sum=r1 + r2;
      return CreateListNode(sum);
    }

    public static long GetNumericValue(ListNode l1)
    {
      StringBuilder sb = new();
      while (l1 != null)
      {
        sb.Append(l1.val);
        l1 = l1.next;
      }
      var st1 = sb.ToString().ToCharArray();
      Array.Reverse(st1);
      long res;
      long.TryParse(new string(st1), out res);
      
      return res;
    }

    private static ListNode CreateListNode(long v)
    {
      var s1 = v.ToString();
      if (s1.Length==1)
      {
       return new ListNode(int.Parse(s1), null);
      }
      var lastNode = new ListNode(0, null);
      var nextNode = new ListNode(0, null);
      for (int i = 0; i <= s1.Length - 1; i++)
      {
        if (i == 0)
        {
          lastNode = new ListNode((int)Char.GetNumericValue(s1[i]), null);
        }
        else
        {
          if (nextNode.val == 0 && nextNode.next == null)
          {
            nextNode = new ListNode((int)Char.GetNumericValue(s1[i]), lastNode);
          }
          else
          {
            nextNode = new ListNode((int)Char.GetNumericValue(s1[i]), nextNode);
          }
        }
      }

      return nextNode;
    }

    public class ListNode
    {
      public int val;
      public ListNode next;
      public ListNode(int val = 0, ListNode next = null)
      {
        this.val = val;
        this.next = next;
      }
    }
  }
}