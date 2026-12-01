using System;
using System.Collections.Generic;
using UnityEngine;

namespace Snow.SwissArmyCode.DesignPattern
{
    public static class ServiceLocator
    {
        public static Dictionary<Type, object> Service { get; private set; }

        static ServiceLocator()
        {
            Service = new();
        }

        public static T Locate<T>()
        {
            if(Service.ContainsKey(typeof(T)))
            {
                return (T)Service[typeof(T)];
            }
            else
            {
                Debug.Log($"{typeof(T)}はサービスロケーターに登録されていません。");
                return default;
            }
        }

        public static void Register<T>(T service)
        {
            if(!Service.ContainsKey(typeof(T)))
            {
                Service.Add(typeof(T), service);
            }
            else
            {
                Debug.Log($"{typeof(T)}は既にサービスロケーターに登録されています。");
            }
        }

        public static void UnRegister<T>()
        {
            if(Service.ContainsKey(typeof(T)))
            {
                Service.Remove(typeof(T));
            }
            else
            {
                Debug.Log($"{typeof(T)}はサービスロケーターに登録されていません。");
            }
        }
    }
}
