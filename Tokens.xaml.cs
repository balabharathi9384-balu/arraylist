using System.Windows;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Media.Media3D;
namespace Arraylist
{
    /// <summary>
    /// Interaction logic for Tokens.xaml
    /// </summary>
    public partial class Tokens : Window
    {
        Queue queue = new Queue();
        public Tokens()
        {
            InitializeComponent();
        }

        private void btnregister_Click(object sender, RoutedEventArgs e)
        {
            //queue.Enqueue(txtname.Text);
            //int token=queue.Count;
            //txttokens.Text=token.ToString();

            List<int> list = new List<int>();
            list.Add(10);
            list.Add(20);
            List<string> list2 = new List<string>();
            list2.Add("bala");

            Stack<int> ints = new Stack<int>();  
            ints.Push(10);
            ints.Push(20);
            ints.Push(30);
            
            
            Queue<string> strings = new Queue<string>();
            strings.Enqueue("a");
            strings.Enqueue("b");
            strings.Enqueue("c");

            Dictionary<int,string> dictionary = new Dictionary<int,string>();
            dictionary.Add(2, "bala");
            dictionary.Add(3, "ramesh");

            SortedDictionary<int,string> sorteddic = new SortedDictionary<int,string>();
            sorteddic.Add(5, "priya");
            sorteddic.Add(2, "gayu");
            sorteddic.Add(4, "nike");

            //unique value and not allowed same value
            HashSet<int> set = new HashSet<int>();
            set.Add(1);
            set.Add(2);

            SortedSet<int> set2 = new SortedSet<int>();
            set2.Add(5);
            set2.Add(2);
            set2.Add(1);

            LinkedList<string> linked= new LinkedList<string>();
            linked.AddFirst("bala");
            linked.AddLast("bharathi");
            linked.AddLast("hari");

            LinkedListNode<string> findnode = linked.Find("hari");
            linked.AddBefore(findnode, "pandi");
            linked.AddAfter(findnode, "durai");
        

        }
    }
}
