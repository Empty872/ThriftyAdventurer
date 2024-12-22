using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;
using UnityEngine.Serialization;

public class ScriptableDataContainer<T, A> : ScriptableObject, IReadOnlyDictionary<T, A>
{
    [FormerlySerializedAs("dictionary")] [SerializeField] private SerializedDictionary<T, A> _dictionary;
    public SerializedDictionary<T, A> Dictionary => _dictionary;

    public IEnumerator<KeyValuePair<T, A>> GetEnumerator()
    {
        return _dictionary.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public int Count => _dictionary.Count;
    public bool ContainsKey(T key) => _dictionary.ContainsKey(key);

    public bool TryGetValue(T key, out A value) => _dictionary.TryGetValue(key, out value);

    public A this[T key] => _dictionary[key];

    public IEnumerable<T> Keys => _dictionary.Keys;
    public IEnumerable<A> Values => _dictionary.Values;
}