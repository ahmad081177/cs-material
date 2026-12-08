/docs/CS_1-2-4_ver_2-63.pdf:
pages 1-27 is the basic material. Currently is called שאלון 899371
pages 28-end the data structure material. Currently is called שאלון 899271
In the previous years, 2016-2023, שאלון 899381 included all the material

/docs/cs-terms-langs.pdf - is a pdf were words in eng-hebrew-arabic as used in the bagruth. they have special termonology in some terms.

/docs/899271 - a folder with bagruth exams and solutions for data structure
/docs/899371 - a folder with bagruth exams and solutions for basics of computer science
/docs/899381 - a folder with bagruth exams and solutions for both: basic and data structue and other material. Usually first chapter, question 1-2 (sometimes 3) is the basic of c#/java and chapter 2, questions 4-6 is the data structure


## Basic Main Topics:
Data types: int, double, char, string, bool
math operations: +,-,/,* (on double and int), ++, --, +=, /=, -=, *=, %
Console: Write, WriteLine, ReadLine, $ for print
String: Length, [i], IndexOf, LastIndexOf, Contains
Math: PI, Max, Min, Abs, Pow, Sqrt, Round
Random: Next(int), Next(int,int), NextDouble
condition: if, if/else, if/else if
Loops:
 - for loop: forward, backward, simple jumps, double or +=3, +=2
 - while loop
 - break
Static Functions: void w/o params, void w/ params, return w/o params, return w/ params
One Dimention Arrays: 
- int[], double[], string[], char[], bool[]
- indices arrays (such as array that is counter of another array's values), for example: array of grades and find num of repeatition of each grade, sort them and more.

Tracking:
given method, build track table of running the method or piece of code.
Mainly with array or number and while (such as extacting digits)

Class:
- with private members
- get/set (void SetX(int x), int GetX())
- ctors: default, with params, copy ctor, ctor calling another one. **no inheritance
- private methods
- public methods

Complex:
- Array of classes
- class of array
- class with another member of type class

static methods: array of classes as member

### Advanced - still in basic material
- switch
- two-dimention array: int[,], double[,], bool[,], string[,], char[,]
- Loop inside loop
- Bubble sort
- Monte carlo for calcuating PI. well defined history story and how to use it in general to calculate the area of unordered shape then to circle inside square to calc the pi.
- After or during loops: Fibonacci not as recursion but as for/while, Armestrong Num, Prime Number,...
- Pythagorus (after or during if/else and Math), ax^2+bx+c.. and more.


## Data structure

### Recusrion:
- mainly tracking
- sometimes: Foo is recusrive, then Goo calls Foo and also it is recursive
- sometimes: Foo calls Goo and Goo calls back Foo
- sometimes: Foo with conditions/loops/array and it is recursive
- also examples of building recusrions: num of digits, sum of digits, power(m,n), Factorial, SumOfArray, MaxItem, Fibonacci, Ackermann, and more...

### Stack<T>: (based on Unit4 and not System.Collections of c#)
Given Methods of Stack is: Stack(), bool IsEmpty, T Pop(), T Top(), void Push(T v), string ToString()
**note: Top and Pop on empty Stack throws exception.

### Queue<T>: (based on Unit4 and not System.Collections of c#)
Given Methods of Queue is: Queue(), bool IsEmpty, T Remove(), T Head(), void Insert(T v), string ToString()
**note: Head and Remove on empty Queue throws exception.

### Node<T>: (based on Unit4 and not System.Collections of c#)
Given Methods of Node<T>: Node(T v), Node( T v, Node<T> next), T GetValue(), Node<T> GetNext(), void SetValue(T v), void SetNext( Node<T> next), bool HasNext(), string ToString()


### BinNode<T>: (based on Unit4 and not System.Collections of c#)
Given Methods of BinNode<T>: BinNode(T value), BinNode( BinNode<T> left, T value, BinNode<T> rght), T GetValue(), void SetValue(T value), BinNode<T> GetLeft(),  BinNode<T> GetRight(), void SetValue(T v), void SetRight( BinNode<T> ), void SetLeft( BinNode<T> ), bool HasLeft(), bool HasRight(), string ToString()

#### DFS and BFS