using System.Collections.Generic;


public static class Random
{
    public static T GetRandomElement<T>(List<T> list) => list[UnityEngine.Random.Range(0, list.Count)];
}