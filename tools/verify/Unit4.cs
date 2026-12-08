// Unit4.cs — a faithful re-implementation of the Bagrut "Unit4" helper classes (NOT System.Collections).
// API taken from docs/material.MD. Purpose: let us COMPILE AND RUN every data-structure example before it goes on a slide.
// Behaviour notes (match the exam's contract): Top/Pop on empty Stack and Head/Remove on empty Queue throw.
using System;
using System.Collections.Generic;
using System.Text;

namespace Unit4.CollectionsLib
{
    public class Node<T>
    {
        private T value;
        private Node<T> next;
        public Node(T v) { value = v; next = null; }
        public Node(T v, Node<T> next) { value = v; this.next = next; }
        public T GetValue() { return value; }
        public Node<T> GetNext() { return next; }
        public void SetValue(T v) { value = v; }
        public void SetNext(Node<T> next) { this.next = next; }
        public bool HasNext() { return next != null; }
        public override string ToString() { return value + "-->" + (next == null ? "null" : next.ToString()); }
    }

    public class BinNode<T>
    {
        private T value;
        private BinNode<T> left, right;
        public BinNode(T value) { this.value = value; }
        public BinNode(BinNode<T> left, T value, BinNode<T> right) { this.left = left; this.value = value; this.right = right; }
        public T GetValue() { return value; }
        public void SetValue(T v) { value = v; }
        public BinNode<T> GetLeft() { return left; }
        public BinNode<T> GetRight() { return right; }
        public void SetLeft(BinNode<T> n) { left = n; }
        public void SetRight(BinNode<T> n) { right = n; }
        public bool HasLeft() { return left != null; }
        public bool HasRight() { return right != null; }
        public override string ToString() { return value.ToString(); }
    }

    public class Stack<T>
    {
        private readonly List<T> items = new List<T>(); // last element = top
        public Stack() { }
        public bool IsEmpty() { return items.Count == 0; }
        public void Push(T v) { items.Add(v); }
        public T Top() { if (IsEmpty()) throw new InvalidOperationException("Stack is empty"); return items[items.Count - 1]; }
        public T Pop() { T t = Top(); items.RemoveAt(items.Count - 1); return t; }
        public override string ToString()
        {
            var sb = new StringBuilder("[");
            for (int i = items.Count - 1; i >= 0; i--) { sb.Append(items[i]); if (i > 0) sb.Append(","); }
            return sb.Append("]").ToString(); // top printed first
        }
    }

    public class Queue<T>
    {
        private readonly List<T> items = new List<T>(); // first element = head
        public Queue() { }
        public bool IsEmpty() { return items.Count == 0; }
        public void Insert(T v) { items.Add(v); }
        public T Head() { if (IsEmpty()) throw new InvalidOperationException("Queue is empty"); return items[0]; }
        public T Remove() { T t = Head(); items.RemoveAt(0); return t; }
        public override string ToString() { return "[" + string.Join(",", items) + "]"; } // head printed first
    }
}
