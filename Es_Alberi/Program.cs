
using AlberiLibrary;
using System.Runtime.CompilerServices;
using System.Xml.Linq;


internal class Program
{


    private static void Visit<T>(Node<T> root)
    {
        if (root == null)
            return;

        Queue<Node<T>> queue = new Queue<Node<T>>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            int count = queue.Count; // numero di nodi nel livello corrente

            while (count > 0)
            {
                Node<T> current = queue.Dequeue();
                Console.Write(current.Value + " ");

                foreach (var child in current.Children)
                    queue.Enqueue(child);

                count--;
            }

            Console.WriteLine(); // vai a capo dopo ogni livello
        }
    }


    private static int CalcolaLivelli(Node<string> root)
    {
        if (root == null)
            return 0;

        if (root.Children.Count == 0)
            return 1;

        int max = 0;

        foreach (var child in root.Children)
        {
            int h = CalcolaLivelli(child);
            if (h > max)
                max = h;
        }

        return 1 + max;
    }






    public static void Main(string[] args)
    {

        Node<string> root = new Node<string>("A");
        Node<string> NodeB = new Node<string>("B");
        Node<string> NodeC = new Node<string>("C");
        Node<string> NodeD = new Node<string>("D");
        Node<string> NodeE = new Node<string>("E");
        Node<string> NodeF = new Node<string>("F");
        Node<string> NodeG = new Node<string>("G");

        root.Children.Add(NodeB);
        root.Children.Add(NodeC);
        root.Children.Add(NodeD);

        NodeC.Children.Add(NodeE);
        NodeC.Children.Add(NodeF);

        NodeF.Children.Add(NodeG);

        /*
         
                   A
                /  |  \
               B   C   D
                  / \
                 E   F
                     |
                     G
                       
                sono 4 livelli (root = 1 livello)
         */


        int nLivelli = CalcolaLivelli(root);
        Visit(root);
        Console.WriteLine($"Numero di livelli di questo albero = {nLivelli}");




    }
}
