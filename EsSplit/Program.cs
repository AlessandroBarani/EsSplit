namespace EsSplit
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Inserisci una stringa con separatore: - ; - e - \\- ");
            string s = Console.ReadLine();
            
        }
        public List<string> DaSplittare(string s)
        {
            while(s == null) 
            {
                Console.WriteLine("Attenzione la stringa non può essere vuota!");
                s = Console.ReadLine();
            }
            for(int i=0; i<s.Length; i++) 
            {
                if (s[i] is ';')
                {
                    if (s[i - 1] is '\\')
                    {
                        Console.WriteLine($"{s}" + ";");
                    }
                    

                }
            }
        }
    }
}