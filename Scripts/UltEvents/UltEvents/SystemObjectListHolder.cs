using System;
using UnityEngine;

namespace UltEvents
{
    //Added by Cam for modder support

    [AddComponentMenu(UltEventUtils.ComponentMenuPrefix + "Data Holders/" + "System Object List Holder")]
    public class SystemObjectListHolder : ValueListHolder<object>
    {
        public void SetFromArray(Array values)
        {
            Clear();
            foreach(object item in values)
            {
                Add(item);
            }
        }
    }
}