using System.Collections.Generic;
using UnityEngine;

namespace UltEvents
{
    //Added by Cam for modder support

    public class ValueHolder<T> : MonoBehaviour
    {
        public T HeldValue
        {
            get => heldValue;
            set => heldValue = value;
        }
        [SerializeField] private T heldValue;

        private static Dictionary<string, T> storage = new();
        public static T GetValue(string key)
            => storage[key];
        public static void SetValue(string key, T value)
            => storage[key] = value;
        public static bool ContainsKey(string key)
            => storage.ContainsKey(key);
        public static bool RemoveKey(string key)
            => storage.Remove(key);
    }
}