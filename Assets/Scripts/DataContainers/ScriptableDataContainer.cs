using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

public class ScriptableDataContainer<T, A> : ScriptableObject, IReadOnlyDictionary<T, A>
{
    [SerializeField] private SerializedDictionary<T, A> dictionary;

    public IEnumerator<KeyValuePair<T, A>> GetEnumerator()
    {
        return dictionary.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public int Count => dictionary.Count;
    public bool ContainsKey(T key) => dictionary.ContainsKey(key);

    public bool TryGetValue(T key, out A value) => dictionary.TryGetValue(key, out value);

    public A this[T key] => dictionary[key];

    public IEnumerable<T> Keys => dictionary.Keys;
    public IEnumerable<A> Values => dictionary.Values;
}