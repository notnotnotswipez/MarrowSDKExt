using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UltEvents
{
    //Added by Cam for modder support

    public class ValueListHolder<T> : MonoBehaviour
    {
        public List<T> HeldValues
        {
            get => heldValues;
            set
            {
                dirtyArray = true;
                heldValues = value;
            }
        }
        [SerializeField] private List<T> heldValues = new();
        public UltEvent<T, int> forItemEvent;

        private T[] heldArray;
        private bool dirtyArray = true;

        public T Get(int index)
            => heldValues[index];
        public void Set(T value, int index)
        {
            heldValues[index] = value;
            dirtyArray = true;
        }
        public void Add(T value)
        {
            heldValues.Add(value);
            dirtyArray = true;
        }
        public void AddRange(List<T> list)
        {
            heldValues.AddRange(list);
            dirtyArray = true;
        }
        public void AddRange(T[] values)
        {
            heldValues.AddRange(values);
            dirtyArray = true;
        }
        public void Remove(T value)
        {
            heldValues.Remove(value);
            dirtyArray = true;
        }
        public void RemoveAt(int index)
        {
            heldValues.RemoveAt(index);
            dirtyArray = true;
        }
        public void RemoveRange(int index, int count)
        {
            heldValues.RemoveRange(index, count);
            dirtyArray = true;
        }
        public void Insert(T value, int index)
        {
            heldValues.Insert(index, value);
            dirtyArray = true;
        }
        public void Clear()
        {
            heldValues.Clear();
            dirtyArray = true;
        }
        public bool Contains(T value)
            => heldValues.Contains(value);
        public int Count()
            => heldValues.Count;
        public T[] ToArray()
        {
            if (dirtyArray)
            {
                heldArray = heldValues.ToArray();
                dirtyArray = false;
            }

            return heldArray;
        }
        public void SetFromArray(T[] values)
        {
            heldValues = values.ToList();
            heldArray = values;
            dirtyArray = false;
        }

        public void ForEachEvent()
        {
			for(int i = 0; i < heldValues.Count; i++)
            {
				T value = heldValues[i];
				forItemEvent?.Invoke(value, i);
            }
        }
    }
}