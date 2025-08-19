namespace Assignment7._2._2
{
    internal class Program
    {
        enum Vowel
        {
           a, e, i, o, u, A, E, I, O, U
        }
        static void Main(string[] args)
        {
            ReverseVowels("intelligent");
        }
        static void ReverseVowels(string s)
        {
            Queue<char> queue = new Queue<char>();
            foreach (char item in s)
            {
                if (Enum.IsDefined(typeof(Vowel), Convert.ToString(item)))
                {
                    queue.Enqueue(item);
                }
            }
            for (int i = s.Length - 1; i >= 0; i--)
            {
                if (Enum.IsDefined(typeof(Vowel), Convert.ToString(s[i])))
                {
                    s = s.Remove(i, 1).Insert(i, queue.Dequeue().ToString());
                }
            }
            Console.WriteLine(s);

        }
    }
}
