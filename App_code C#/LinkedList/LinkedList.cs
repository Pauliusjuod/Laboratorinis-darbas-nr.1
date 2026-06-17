using Lab3;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Xml.Linq;

namespace Lab3
{
    /// <summary>
    /// A sealed class that manages a custom singly linked list of SelectedRectangle objects. 
    /// </summary>
    public sealed class LinkedList<type> : IEnumerable<type> where type : IComparable<type>, IEquatable<type>, new()
    {
        /// <summary>
        /// Private nested class representing a single element (node) in the list. 
        /// </summary>
        private sealed class Node<type>
        {
            public type Data { get; set; }// The actual data stored in the node
            public Node<type> Link { get; set; }// Reference (pointer) to the next node
            /// <summary>
            /// Node constructor.
            /// </summary>
            /// <param name="value">The data value to store</param>
            /// <param name="link">The next node address</param>
            public Node(type value, Node<type> link)
            {
                Data = value;
                this.Link = link;
            }
        }
        private Node<type> tail;// Sentinel node marking the end of the list
        private Node<type> head;// Sentinel node marking the start of the list
        private Node<type> headFifo;// Pointer to the last added element to facilitate O(1) appending
        private Node<type> d;// Pointer used for iterating through the list (cursor)
        private int Count;// Tracks the total number of items in the list
        /// <summary>
        /// Constructor: Initializes an empty list with sentinel nodes.
        /// </summary>
        public LinkedList()
        {
            tail = new Node<type>(new type(), null);
            head = new Node<type>(new type(), tail);
            headFifo = head;
            d = null;
            Count = 0;
        }
        /// <summary>
        /// Adds a new SelectedRectangle to the end of the list.
        /// </summary>
        /// <param name="rec">The object of generic type to be appended</param>
        public void Append(type rec)
        {
            headFifo.Link = new Node<type>(rec, tail);
            headFifo = headFifo.Link;
            Count++;
        }
        /// <summary>
        /// Returns an enumerator that iterates through the data in the linked list. 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<type> GetEnumerator()
        {
            for (Node<type> current = head.Link; current.Link != null; current = current.Link)
            {
                yield return current.Data;
            }
        }
        /// <summary>
        /// Non-generic enumerator implementation required by IEnumerable. 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        IEnumerator IEnumerable.GetEnumerator()
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// Returns the number of elements currently in the list.
        /// </summary>
        /// <returns></returns>
        public int GetCount()
        {
            int count = Count;
            return count;
        }
        /// <summary>
        /// Checks if the list contains a specific object. 
        /// </summary>
        /// <param name="other">The object to search for</param>
        /// <returns></returns>
        public bool Contains(object other)
        {
            for (d = head.Link; d.Link != null; d = d.Link)
            {
                if (d.Data.Equals(other))
                {
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// Determines whether the linked list is empty. 
        /// </summary>
        /// <returns></returns>
        public bool IsEmpty()
        {
            return head.Link == tail;
        }
        /// <summary>
        /// Clears all elements from the list and resets pointers. 
        /// </summary>
        public void ClearList()
        {
            head.Link = tail;
            headFifo = head;
            d = null;
            Count = 0;
        }
        /// <summary>
        /// Deletes the first occurrence of a specific object from the list. 
        /// </summary>
        /// <param name="objectt"></param>
        public void Delete(type objectt)
        {
            Node<type> current = head;
            while (current.Link != tail)
            {

                if (current.Link.Data.Equals(objectt))
                {
                    if (current.Link == headFifo)
                    {
                        headFifo = current;
                    }
                    current.Link = current.Link.Link;
                    Count--;
                    d = null;
                    return;
                }
                current = current.Link;
            }
        }
        /// <summary>
        /// Sorts the elements in the list using the Selection Sort algorithm. 
        /// </summary>
        public void Sort()
        {
            for (Node<type> d1 = head.Link; d1.Link != null; d1 = d1.Link)
            {
                Node<type> min = d1;
                for (Node<type> d2 = d1.Link; d2.Link != null; d2 = d2.Link)
                {
                    if (d2.Data.CompareTo(min.Data) < 0)
                    {
                        min = d2;
                    }
                }
                    type temp = d1.Data;
                    d1.Data = min.Data;
                    min.Data = temp;
            }
        }
    }
}