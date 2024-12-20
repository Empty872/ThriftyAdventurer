using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public static class Random
{
    public static T GetRandomItem<T>(this List<T> list)
    {
        return list[UnityEngine.Random.Range(0, list.Count)];
    }

    public static T GetRandomItem<T>(this Array array)
    {
        return (T)array.GetValue(UnityEngine.Random.Range(0, array.Length));
    }

    public static Vector3 GetRandomPoint(this Bounds bounds)
    {
        var x = UnityEngine.Random.Range(bounds.min.x, bounds.max.x);
        var y = UnityEngine.Random.Range(bounds.min.y, bounds.max.y);
        var z = UnityEngine.Random.Range(bounds.min.z, bounds.max.z);
        return new Vector3(x, y, z);
    }
}