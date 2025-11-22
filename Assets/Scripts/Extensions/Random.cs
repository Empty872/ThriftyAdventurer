using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public static class Random
{
    public static T GetRandomElement<T>(this List<T> list)
    {
        return list[UnityEngine.Random.Range(0, list.Count)];
    }

    public static T GetRandomElement<T>(this Array array)
    {
        return (T)array.GetValue(UnityEngine.Random.Range(0, array.Length));
    }

    public static T GetRandomElement<T>(this Dictionary<T, int> dictionary)
    {
        var sum = dictionary.Values.Sum();
        var randomNumber = UnityEngine.Random.Range(0, sum);
        foreach (var pair in dictionary)
        {
            if (pair.Value > randomNumber) return pair.Key;
            randomNumber -= pair.Value;
        }

        throw new Exception("Something wrong in random logic");
    }

    public static T GetRandomElement<T>(this Dictionary<T, float> dictionary)
    {
        var sum = dictionary.Values.Sum();
        var randomNumber = UnityEngine.Random.Range(0, sum);
        foreach (var pair in dictionary)
        {
            if (pair.Value > randomNumber) return pair.Key;
            randomNumber -= pair.Value;
        }

        throw new Exception("Something wrong in random logic");
    }

    public static List<T> GetRandomElements<T>(this Dictionary<T, int> dictionary, int count,
        bool canReturnSame = false, bool canReturnMore = true)
    {
        if (!canReturnMore && count > dictionary.Count)
        {
            throw new Exception($"count must be less or equal dictionary.Count");
        }

        var result = new List<T>();
        var sum = dictionary.Values.Sum();
        var randomNumber = UnityEngine.Random.Range(0, sum);
        while (result.Count < count && result.Count < dictionary.Count)
        {
            foreach (var pair in dictionary)
            {
                if (result.Contains(pair.Key))
                {
                    continue;
                }

                if (pair.Value > randomNumber)
                {
                    result.Add(pair.Key);
                    if (!canReturnSame)

                    {
                        sum -= randomNumber;
                        randomNumber = UnityEngine.Random.Range(0, sum);
                    }

                    break;
                }

                randomNumber -= pair.Value;
            }
        }

        return result;
    }

    public static List<T> GetRandomElements<T>(this Dictionary<T, float> dictionary, int count,
        bool canReturnSame = false, bool canReturnMore = true)
    {
        if (!canReturnMore && count > dictionary.Count)
        {
            throw new Exception($"count must be less or equal dictionary.Count");
        }

        var result = new List<T>();
        var sum = dictionary.Values.Sum();
        var randomNumber = UnityEngine.Random.Range(0, sum);
        bool needContinue = false;
        while (result.Count < count && result.Count < dictionary.Count)
        {
            needContinue = false;
            foreach (var pair in dictionary)
            {
                if (!canReturnSame && result.Contains(pair.Key))
                {
                    continue;
                }

                if (pair.Value > randomNumber)
                {
                    result.Add(pair.Key);
                    if (!canReturnSame)

                    {
                        sum -= pair.Value;
                        randomNumber = UnityEngine.Random.Range(0, sum);
                    }

                    needContinue = true;
                    break;
                }

                randomNumber -= pair.Value;
            }

            if (!needContinue)
            {
                throw new Exception(
                    $"{string.Join(", ", dictionary.Keys)}, {string.Join(", ", dictionary.Values)}, {sum}, {randomNumber}, {result.Count}, {count}");
            }
        }

        return result;
    }

    public static Vector3 GetRandomPoint(this Bounds bounds)
    {
        var x = UnityEngine.Random.Range(bounds.min.x, bounds.max.x);
        var y = UnityEngine.Random.Range(bounds.min.y, bounds.max.y);
        var z = UnityEngine.Random.Range(bounds.min.z, bounds.max.z);
        return new Vector3(x, y, z);
    }
}