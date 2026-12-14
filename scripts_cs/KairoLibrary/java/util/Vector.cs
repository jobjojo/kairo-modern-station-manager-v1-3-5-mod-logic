using System.Collections;
using System.Collections.Generic;

namespace java.util;

public class Vector : Vector<object>
{
	public Vector()
	{
	}

	public Vector(int initialCapacity)
	{
	}

	public Vector(int initialCapacity, int capacityIncrement)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}
}
public class Vector<T> : IEnumerable, IVector
{
	protected List<object> list_;

	public List<object> List => null;

	public static implicit operator Vector(Vector<T> list)
	{
		return null;
	}

	public static bool operator !=(Vector<T> a, Vector b)
	{
		return false;
	}

	public static bool operator ==(Vector<T> a, Vector b)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public Vector()
	{
	}

	public Vector(int initialCapacity)
	{
	}

	public Vector(int initialCapacity, int capacityIncrement)
	{
	}

	public void AddElement(T obj)
	{
	}

	public void Add(T obj)
	{
	}

	public void Add(int index, T obj)
	{
	}

	public int Capacity()
	{
		return 0;
	}

	public bool Contains(T elem)
	{
		return false;
	}

	public void CopyInto(T[] anArray)
	{
	}

	public T Get(int index)
	{
		return default;
	}

	public T ElementAt(int index)
	{
		return default;
	}

	public void EnsureCapacity(int minCapacity)
	{
	}

	public T FirstElement()
	{
		return default;
	}

	public int IndexOf(T elem)
	{
		return 0;
	}

	public int IndexOf(T elem, int index)
	{
		return 0;
	}

	public void InsertElementAt(T obj, int index)
	{
	}

	public bool IsEmpty()
	{
		return false;
	}

	public T LastElement()
	{
		return default;
	}

	public int LastIndexOf(T elem)
	{
		return 0;
	}

	public int LastIndexOf(T elem, int index)
	{
		return 0;
	}

	public void RemoveAllElements()
	{
	}

	public void Clear()
	{
	}

	public bool Remove(T obj)
	{
		return false;
	}

	public bool RemoveElement(T obj)
	{
		return false;
	}

	public void Remove(int index)
	{
	}

	public void RemoveElementAt(int index)
	{
	}

	public void Set(T obj, int index)
	{
	}

	public void SetElementAt(T obj, int index)
	{
	}

	public void SetSize(int newSize)
	{
	}

	public int Size()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	public void TrimToSize()
	{
	}

	public T[] ToArray()
	{
		return null;
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}
}
