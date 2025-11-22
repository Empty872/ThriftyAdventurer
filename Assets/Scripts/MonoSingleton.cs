using System;
using UnityEngine;


public class MonoSingleton<T> : MonoBehaviour
    where T : MonoSingleton<T>
{
    private static T instance;
    private static bool initialized;

    public static T Instance
    {
        get
        {
            if (initialized)
            {
                return instance;
            }
    
            var objs = FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID);
            switch (objs.Length)
            {
                case 0:
                {
                    return null;
                }
            }
    
            objs[0].Initialize();
    
            return instance;
        }
    }

    protected virtual void Awake()
    {
        if (instance == null)
        {
            Initialize();
        }
        else if (instance != this)
        {
            Destroy(this);
            throw new Exception($"Duplicated {typeof(T)} singleton object in this scene!");
        }
    }

    private void Initialize()
    {
        instance = (T)this;
        initialized = true;
    }
}