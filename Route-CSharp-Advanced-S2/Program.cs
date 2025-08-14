using System.Collections;

namespace Route_CSharp_Advanced_S2
{
    internal class Program
    {
        public static void Swap(ref int x, ref int y)
        {
            int temp = x;
            x = y;
            y = temp;
        }

        static void Main(string[] args) 
        { 
            #region 1 - Bubble Sort
            int[] a1 = { 7, 3, 4, 1, 5, 6 };
            BubbleSort(a1);
            Console.WriteLine("Q1: " + string.Join(" ", a1));
            Console.WriteLine("===========================================");
            #endregion

            #region 2 - Reverse ArrayList
            ArrayList lst1 = new ArrayList() { 1, 2, 3, 4 };
            ReverseArrayList(lst1);
            Console.WriteLine("Q2: " + string.Join(" ", lst1.ToArray()));
            Console.WriteLine("===========================================");
            #endregion

            #region 3 - Count > X
            int[] a2 = { 11, 5, 3 };
            int[] q = { 1, 5, 13 };
            Console.WriteLine("Q3:");
            CountGreater(a2, q);
            Console.WriteLine("===========================================");
            #endregion

            #region 4 - Palindrome
            int[] a3 = { 1, 5, 3, 6, 7 };
            Console.WriteLine("Q4: " + (IsPal(a3)? "YES" : "NO"));
            Console.WriteLine("===========================================");
            #endregion

            #region 5 - Reverse Queue
            Queue<int> qq1 = new Queue<int>(new int[] { 1, 2, 3 });
            RevQueue(qq1);
            Console.WriteLine("Q5: " + string.Join(" ", qq1));
            Console.WriteLine("===========================================");
            #endregion

            #region 6 - Balanced
            Console.WriteLine("Q6: " + (IsBal("[()]{}") ? "Balanced" : "Not Balanced"));
            Console.WriteLine("===========================================");
            #endregion

            #region 7 - Remove Duplicates
            int[] a4 = { 1, 2, 2, 3, 4, 5, 5 };
            Console.WriteLine("Q7: " + string.Join(" ", RemoveDup(a4)));
            Console.WriteLine("===========================================");
            #endregion

            #region 8 - Remove Odd
            ArrayList lst2 = new ArrayList() { 1, 2, 3, 4, 5, 6 };
            RemoveOdd(lst2);
            Console.WriteLine("Q8: " + string.Join(" ", lst2.ToArray()));
            Console.WriteLine("===========================================");
            #endregion

            #region 9 - Mixed Queue
            Console.WriteLine("Q9:");
            MixedQueue();
            Console.WriteLine("===========================================");
            #endregion

            #region 10 - Search in Stack
            Stack<int> st1 = new Stack<int>(new int[] { 10, 20, 30, 40, 50 });
            SearchStack(st1, 30);
            Console.WriteLine("===========================================");
            #endregion

            #region 11 - Intersection
            int[] x1 = { 1, 2, 3, 4, 4 };
            int[] x2 = { 10, 4, 4 };
            Console.WriteLine("Q11: " + string.Join(" ", Intersect(x1, x2)));
            Console.WriteLine("===========================================");
            #endregion

            #region 12 - Sublist sum
            List<int> l1 = new List<int>() { 1, 2, 3, 7, 5 };
            var sub = FindSub(l1, 12);
            Console.WriteLine("Q12: " + (sub.Count > 0 ? string.Join(" ", sub) : "Not Found"));
            Console.WriteLine("===========================================");
            #endregion

            #region 13 - Reverse first K in Queue
            Queue<int> qq2 = new Queue<int>(new int[] { 1, 2, 3, 4, 5 });
            RevFirstK(qq2, 3);
            Console.WriteLine("Q13: " + string.Join(" ", qq2));
            Console.WriteLine("===========================================");
            #endregion
        }

        #region 1 - Bubble Sort
        static void BubbleSort(int[] arr)
            {
                for (int i = 0; i < arr.Length - 1; i++)
                {
                    bool sw = false;
                    for (int j = 0; j < arr.Length - 1 - i; j++)
                    {
                        if (arr[j] > arr[j + 1])
                        {
                            Swap(ref arr[j], ref arr[j + 1]);
                            sw = true;
                        }
                    }
                    if (!sw) break;
                }
            }
            #endregion

        #region 2 - Reverse ArrayList
        static void ReverseArrayList(ArrayList l)
        {
            int i = 0, j = l.Count - 1;
            while (i < j)
            {
                object tmp = l[i];
                l[i] = l[j];
                l[j] = tmp;
                i++; j--;
            }
        }
        #endregion

        #region 3 - Count > X
        static void CountGreater(int[] arr, int[] qs)
        {
            foreach (var x in qs)
            {
                int c = 0;
                foreach (var n in arr)
                    if (n > x) c++;
                Console.WriteLine(c);
            }
        }
        #endregion

        #region 4 - Palindrome
        static bool IsPal(int[] arr)
        {
            int i = 0, j = arr.Length - 1;
            while (i < j)
            {
                if (arr[i] != arr[j]) return false;
                i++; j--;
            }
            return true;
        }
        #endregion

        #region 5 - Reverse Queue
        static void RevQueue(Queue<int> q)
        {
            Stack<int> s = new Stack<int>();
            while (q.Count > 0) s.Push(q.Dequeue());
            while (s.Count > 0) q.Enqueue(s.Pop());
        }
        #endregion

        #region 6 - Balanced Parentheses
        static bool IsBal(string str)
        {
            Stack<char> stack = new Stack<char>();
            Dictionary<char, char> bracketPairs = new Dictionary<char, char>()
            {
                {')', '('},
                {']', '['},
                {'}', '{'}
            };

            foreach (char c in str)
            {
                if (c == '(' || c == '[' || c == '{')
                {
                    stack.Push(c);
                }
                else if (bracketPairs.ContainsKey(c))
                {
                    if (stack.Count == 0 || stack.Pop() != bracketPairs[c])
                    {
                        return false;
                    }
                }
            }

            return stack.Count == 0;
        }
        #endregion

        #region 7 - Remove Duplicates
        static int[] RemoveDup(int[] arr)
        {
            List<int> r = new List<int>();
            foreach (var n in arr)
                if (!r.Contains(n)) r.Add(n);
            return r.ToArray();
        }
        #endregion

        #region 8 - Remove Odd
        static void RemoveOdd(ArrayList l)
        {
            for (int i = l.Count - 1; i >= 0; i--)
                if ((int)l[i] % 2 != 0) l.RemoveAt(i);
        }
        #endregion

        #region 9 - Mixed Queue
        static void MixedQueue()
        {
            Queue q = new Queue();
            q.Enqueue(1);
            q.Enqueue("Apple");
            q.Enqueue(5.28);
            foreach (var item in q) Console.WriteLine(item);
        }
        #endregion

        #region 10 - Search in Stack
        static void SearchStack(Stack<int> s, int t)
        {
            int c = 0;
            foreach (var n in s)
            {
                c++;
                if (n == t)
                {
                    Console.WriteLine($"Q10: Target was found successfully and the count = {c}");
                    return;
                }
            }
            Console.WriteLine("Q10: Target was not found");
        }
        #endregion

        #region 11 - Intersection
        static List<int> Intersect(int[] a, int[] b)
        {
            List<int> r = new List<int>();
            List<int> lb = new List<int>(b);
            foreach (var n in a)
                if (lb.Contains(n))
                {
                    r.Add(n);
                    lb.Remove(n);
                }
            return r;
        }
        #endregion

        #region 12 - Find Sublist Sum
        static List<int> FindSub(List<int> l, int target)
        {
            for (int i = 0; i < l.Count; i++)
            {
                int sum = 0;
                for (int j = i; j < l.Count; j++)
                {
                    sum += l[j];
                    if (sum == target)
                        return l.GetRange(i, j - i + 1);
                }
            }
            return new List<int>();
        }
        #endregion

        #region 13 - Reverse First K in Queue
        static void RevFirstK(Queue<int> q, int k)
        {
            Stack<int> s = new Stack<int>();
            for (int i = 0; i < k; i++) s.Push(q.Dequeue());
            while (s.Count > 0) q.Enqueue(s.Pop());
            int size = q.Count;
            for (int i = 0; i < size - k; i++) q.Enqueue(q.Dequeue());
        }
        #endregion
    }
}
