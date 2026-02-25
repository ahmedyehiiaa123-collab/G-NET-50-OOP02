using System;
using System.Collections.Generic;
using System.Text;
/*
 a) it is called indexer access object like array
 b) error because Index 10 is out of range.
 c)Yes, as long as they have different parameter types 
 
 */
namespace Assignment2
{
    public class StudentRegister
    {
        private string[] names = new string[5];

        public string this[int index]
        {
            get { return names[index]; }
            set
            {
                if (index < 0 || index >= names.Length)
                    throw new IndexOutOfRangeException("Invalid index");



                names[index] = value;
            }
        }

        public string this[string name]
        {
            get
            {
                foreach (var item in names)
                {
                    if (item == name)
                        return item;
                }
                return null;
            }
        }

    }
    

    class Program
    {
        static void Main(string[] args)
        {

        }
    }
}

