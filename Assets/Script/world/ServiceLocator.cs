using System;
using System.Collections.Generic;
using UnityEngine;

public static class ServiceLocator
{
    private static readonly Dictionary<Type, object> services = new Dictionary<Type, object>();

    public static void Register<T>(T service)
    {
        Type type = typeof(T);
        if (services.ContainsKey(type))
        {
            Debug.LogWarning($"Service of type {type} is already registered. Overwriting.");
            services[type] = service;
        }
        else
        {
            services.Add(type, service);
        }
    }

    public static void Unregister<T>()
    {
        Type type = typeof(T);
        if (services.ContainsKey(type))
        {
            services.Remove(type);
        }
    }

    public static T Get<T>(bool logErrorIfMissing = true)
    {
        Type type = typeof(T);
        if (services.TryGetValue(type, out var service))
        {
            return (T)service;
        }
        
        if (logErrorIfMissing)
        {
            Debug.LogError($"Service of type {type} not registered!");
        }
        return default;
    }
}
