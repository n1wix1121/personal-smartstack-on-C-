/*
    Умный стек SmartStack<T>

    1) Создать собственный стек на основе обычного массива.
    2) Использовать приватные поля:
        массив для хранения элементов.
        количество элементов в стеке.
    3) Реализовать три конструктора:
        без параметров (емкость 4).
        с указанием емкости.
        из коллекции IEnumerable<T>.
    4) Реализовать методы:
        Push - добавление элемента;
        PushRange - добавление нескольких элементов.
        Pop - удаление верхнего элемента.
        Peek - просмотр верхнего элемента.
        Contains - проверка наличия элемента.
    5) При нехватке места увеличивать массив в два раза.
    6) Добавить свойства Count и Capacity.
    7) Реализовать IEnumerable<T> для перебора.
        элементов от вершины к основанию.
    8) Добавить индексатор для получения элемента по глубине.
*/

using System;
using System.Collections;
using System.Collections.Generic;

public class SmartStack<T> : IEnumerable<T>
{
    private T[] _items;
    private int _count;

    public int Count
    {
        get { return _count; }
    }

    public int Capacity
    {
        get { return _items.Length; }
    }

    // конструктор без параметров
    public SmartStack()
    {
        _items = new T[4];
        _count = 0;
    }

    // конструктор с указанием ёмкости
    public SmartStack(int capacity)
    {
        if (capacity < 0)
        {
            throw new ArgumentOutOfRangeException("capacity");
        }

        _items = new T[capacity];
        _count = 0;
    }

    // конструктор из коллекции
    public SmartStack(IEnumerable<T> collection)
    {
        if (collection == null)
        {
            throw new ArgumentNullException("collection");
        }

        _items = new T[4];
        _count = 0;

        foreach (T item in collection)
        {
            Push(item);
        }

        T[] newItems = new T[_count];

        for (int i = 0; i < _count; i++)
        {
            newItems[i] = _items[i];
        }

        _items = newItems;
    }

    // добавление элемента
    public void Push(T item)
    {
        if (_count == _items.Length)
        {
            int newCapacity = _items.Length * 2;

            if (newCapacity == 0)
            {
                newCapacity = 4;
            }

            T[] newItems = new T[newCapacity];

            for (int i = 0; i < _count; i++)
            {
                newItems[i] = _items[i];
            }

            _items = newItems;
        }

        _items[_count] = item;
        _count++;
    }

    // добавление нескольких элементов
    public void PushRange(IEnumerable<T> collection)
    {
        if (collection == null)
        {
            throw new ArgumentNullException("collection");
        }

        foreach (T item in collection)
        {
            Push(item);
        }
    }

    // удаление верхнего элемента
    public T Pop()
    {
        if (_count == 0)
        {
            throw new InvalidOperationException("Стек пуст");
        }

        _count--;

        T item = _items[_count];
        _items[_count] = default(T);

        return item;
    }

    // просмотр верхнего элемента
    public T Peek()
    {
        if (_count == 0)
        {
            throw new InvalidOperationException("Стек пуст");
        }

        return _items[_count - 1];
    }

    // проверка наличия элемента
    public bool Contains(T item)
    {
        for (int i = 0; i < _count; i++)
        {
            if (EqualityComparer<T>.Default.Equals(_items[i], item))
            {
                return true;
            }
        }

        return false;
    }

    // получение элемента по глубине
    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _count)
            {
                throw new ArgumentOutOfRangeException("index");
            }

            return _items[_count - 1 - index];
        }
    }

    // перебор элементов от вершины к основанию
    public IEnumerator<T> GetEnumerator()
    {
        for (int i = _count - 1; i >= 0; i--)
        {
            yield return _items[i];
        }
    }

    // реализация обычного IEnumerable
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

class Program
{
    static void Main()
    {
        SmartStack<int> stack = new SmartStack<int>();

        stack.Push(1);
        stack.Push(2);
        stack.Push(3);

        int[] numbers = { 4, 5, 6 };
        stack.PushRange(numbers);

        Console.WriteLine("Элементы стека:");
        foreach (int item in stack)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine($"\nКоличество элементов: {stack.Count}");

        Console.WriteLine($"Ёмкость стека: {stack.Capacity}");

        Console.WriteLine($"\nВерхний элемент: {stack.Peek()}");

        Console.WriteLine($"Есть число 2: {stack.Contains(2)}");
        Console.WriteLine($"Есть число 10: {stack.Contains(10)}");

        Console.WriteLine($"\nЭлемент по глубине 0: {stack[0]}");
        Console.WriteLine($"Элемент по глубине 2: {stack[2]}");

        Console.WriteLine($"\nУдалённый элемент: {stack.Pop()}");

        Console.WriteLine($"Новая вершина: {stack.Peek()}");

        Console.WriteLine("\nСтек после удаления:");

        foreach (int item in stack)
        {
            Console.WriteLine(item);
        }
    }
}
