public static class RuntimeArrayUtil
{
public static void Add<T>( ref T[] array, T item)
{
System.Array.Resize( ref array, array.Length + 1 );
array[array.Length - 1 ] = item;
}

public static void Insert<T>( ref T[] array, T item, int index)
{
System.Array.Resize( ref array, array.Length + 1 );
var length = array.Length;
for (var i = index; i < length - 1 ; i++)
{
  array[i + 1 ] = array[i];
}
array[index] = item;
}

public static void Remove<T>( ref T[] array, T item)
{
var index = FindIndex(array, item);
if (index < 0 )
  return ;
var length = array.Length;
for (var i = index; i < length - 1 ; i++)
{
  array[i] = array[i + 1 ];
}
System.Array.Resize( ref array, length - 1 );
}

public static void RemoveAt<T>( ref T[] array, int index)
{
Remove( ref array, array[index]);
}

public static int FindIndex<T>(T[] array, T item)
{
var index = - 1 ;
for ( int i = 0 ; i < array.Length; i++)
{
  if (!array[i].Equals(item))
    continue ;
  return i;
}
return index;
}

public static void Clear<T>( ref T[] array)
{
System.Array.Clear(array, 0 , array.Length);
System.Array.Resize( ref array, 0 );
}

public static bool Contains<T>(T[] array, T item)
{
return FindIndex(array, item) >= 0 ;
}
}
