using System.Windows;
using System.Collections;
using System.Collections.Specialized;
namespace Arraylist
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnarraylist_Click(object sender, RoutedEventArgs e)
        {
            //Array string[]
            //Fixed size
            //String,int,double
            string[] names = { "C#", "java", "python" };

            ArrayList arraylist = new ArrayList(8) { "balu", "nila", "vicky" };
            int count=arraylist.Count;
            MessageBox.Show(arraylist[2].ToString());

            MessageBox.Show(arraylist.Capacity.ToString());
            arraylist.Add("Hello");
            arraylist.Add(100);
            arraylist.Add(12.33);
            arraylist.Add('A');
            MessageBox.Show(arraylist.Capacity.ToString());
            arraylist.Add(100);
            arraylist.Add(12.33);
            arraylist.Add('A');
            arraylist.Add(100);
            MessageBox.Show(arraylist.Capacity.ToString());
            arraylist.TrimToSize();
            MessageBox.Show(arraylist.Capacity.ToString());
            arraylist.Add(100);
            MessageBox.Show(arraylist.Capacity.ToString());
            arraylist.Insert(2, "Bala");
            arraylist.AddRange(names);
            arraylist.InsertRange(4, names);
            arraylist.Remove(100);
            arraylist.RemoveAt(2);
            arraylist.RemoveRange(4, 4);
            arraylist.Sort();
            cmbarray.ItemsSource = arraylist;

            foreach(object item in arraylist)
            {
                //cmbarray.Items.Add(item);
                MessageBox.Show(item.ToString());
            }
            for (int i = 0; i < arraylist.Count; i++)
            {
                MessageBox.Show(arraylist[i].ToString());
            }
            if(arraylist.Contains("java"))
            {
                MessageBox.Show("Found");

            }
            else
            {
                MessageBox.Show("Not Found");
            }


        }

        private void btnhashtable_Click(object sender, RoutedEventArgs e)
        {
            //Hashtable ht = new Hashtable();
            Hashtable ht = new();
            ht.Add(100, "Valli");
            ht.Add(101, "Marish");
            ht.Add(102, "Ramesh");
            ht.Add(103, "Nathan");
            ht.Add(104, "Thiru");
            ht.Add("Sno", true);
            MessageBox.Show(ht[100].ToString());

            foreach (object item in ht.Keys)
            {
                MessageBox.Show(item.ToString());
            }
            foreach (object item in ht.Values)
            {
                MessageBox.Show(item.ToString());
            }
            foreach(DictionaryEntry item in ht)
            {
                MessageBox.Show($"{item.Key.ToString()}:{item.Value.ToString()}");
            }
            ht.Remove(100);
            ht.Clear();
            int count=ht.Count;
            bool existskey=ht.ContainsKey(100);
            bool existsvalue = ht.ContainsValue(100);
        }

      

        private void btnStack_Click(object sender, RoutedEventArgs e)
        {
            Stack stack = new Stack();  
            stack.Push("c#");
            stack.Push("java");
            stack.Push("Python");
            stack.Push("javascript");
            string value =stack.Peek().ToString();
            MessageBox.Show(value);
            stack.Pop();
            value = stack.Peek().ToString();
            MessageBox.Show(value);

            for (int i = 0; i < stack.Count; i++)
            {
                string val=stack.Pop().ToString();
                MessageBox.Show("");
            }



        }
        private void btnQueue_Click(object sender, RoutedEventArgs e)
        {
            Queue queue = new Queue();
            queue.Enqueue("C#");
            queue.Enqueue("java");
            queue.Enqueue("python");
            queue.Enqueue("Javascript");
            string value = queue.Peek().ToString();
            MessageBox.Show(value);
            object outvalue=queue.Dequeue();
            MessageBox.Show(outvalue.ToString());

            foreach (var item in queue)
            {
                MessageBox.Show(item.ToString()); 
            }


        }

        private void btnsort_Click(object sender, RoutedEventArgs e)
        {
            SortedList sortedList = new SortedList();
            sortedList.Add(10, "C#");
            sortedList.Add(7, "Java");
            sortedList.Add(5, "Python");
            sortedList.Add(20, "Javascript");
            string value = sortedList[7].ToString();
            string val1 = sortedList.GetByIndex(2).ToString();

            foreach (DictionaryEntry item in sortedList)
            {
                MessageBox.Show($"{item.Key.ToString()}:{item.Value.ToString()}");
            }


        }

        private void btnbitarray_Click(object sender, RoutedEventArgs e)
        {
            BitArray bitArray = new BitArray(3);
            bitArray.Set(0,true);
            bitArray.Set(1,false);
            bool value = bitArray[0];
            MessageBox.Show(value.ToString());

        }

        private void btnnamevalue_Click(object sender, RoutedEventArgs e)
        {
            //similar to hashtable but key is string and value is string
            //key value duplicate
            NameValueCollection nameValueCollection= new NameValueCollection();
            nameValueCollection.Add("100", "c#");
            nameValueCollection.Add("100", "c#");
            nameValueCollection.Add("102", "java");
         


        }

        private void btnstringcollection_Click(object sender, RoutedEventArgs e)
        {
            //similar to arraylist but only string
            StringCollection strings = new StringCollection();
            strings.Add("c#");
            strings.Add("java");
            strings.Add("javascript");
            foreach (String item in strings) 
            {
                MessageBox.Show(item);
            }
            strings.Remove("c#");
            foreach(String item in strings)

            { 
                MessageBox.Show(item);
            }
        }

        private void btnstringdictionary_Click(object sender, RoutedEventArgs e)
        {
            //key value only string allowed
            StringDictionary stringDictionary = new StringDictionary();
            stringDictionary.Add("100", "c#");
            stringDictionary.Add("101", "java");
            stringDictionary.Add("102", "python");
            int count=stringDictionary.Count;


        }

        private void btnhybrid_Click(object sender, RoutedEventArgs e)
        {
            //small or large data
            HybridDictionary hybridDictionary = new HybridDictionary();
            hybridDictionary.Add(100, "java");
            hybridDictionary.Add(101, "javascript");
            hybridDictionary.Add(102, "c#");
            hybridDictionary.Remove(100);
            foreach (object item in hybridDictionary)
            {
                MessageBox.Show(item.ToString());
            }



        }

        private void btnlist_Click(object sender, RoutedEventArgs e)
        {
            //similar to hashtable
            //smalldata
            ListDictionary listDictionary = new ListDictionary();
            listDictionary.Add(100, "java");
            listDictionary.Add(101, "python");
            listDictionary.Add(102, "books");
            foreach(object item in listDictionary)
            { 
                MessageBox.Show(item.ToString()); 
            }

        }
    }
}