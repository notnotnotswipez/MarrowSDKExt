using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;
using System.Linq;

namespace UltEvents.Editor
{
    //Added by Cam as a replacement to the very laggy base UltEvents search menu
    public class TypePicker : EditorWindow
    {
        private TextField searchBar;
        private ListView searchList;

        public event Action<Type> OnSelect;

        private Dictionary<string, Type> allTypes = new();
        private List<string> searchItems = new();

        internal static TypePicker Create(Dictionary<string, Type> types)
        {
            //Initialize and cache types
            TypePicker instance = CreateInstance<TypePicker>();
            instance.titleContent = new UnityEngine.GUIContent("Pick a Type");
            instance.allTypes = types;
            return instance;
        }

        private void OnEnable()
        {
            //Upper menu search bar text field
            searchBar = new TextField();
            searchBar.RegisterValueChangedCallback(_ => Search());

            //Entire list of items
            searchList = new ListView();
            searchList.style.paddingLeft = searchList.style.paddingTop = searchList.style.paddingBottom = 5f;
#if UNITY_2022_1_OR_NEWER
            searchList.itemsChosen += ItemsChosen;
#else
            searchList.onItemsChosen += ItemsChosen;
#endif

            rootVisualElement.Add(searchBar);
            rootVisualElement.Add(searchList);
        }

        private void OnBecameVisible()
        {
            Search(); //Initial on-open search, cannot happen in OnEnable due to timing

            searchBar.Focus(); //Also want to make sure we are focused on our typing input
        }

        private void ItemsChosen(IEnumerable<object> items)
        {
            foreach (object item in items)
            {
                if (allTypes.TryGetValue(item.ToString(), out Type type))
                {
                    //Actually selected an item
                    OnSelect.Invoke(type);
                    break;
                }
            }
        }

        private void Search()
        {
            string searchQuery = searchBar.text.ToLower();
            
            //Build out entire search list
            searchItems = new();
            searchItems.AddRange(from KeyValuePair<string, Type> t in allTypes
                                 let key = t.Key
                                 let value = t.Value
                                 where key.ToLower().Contains(searchQuery) && Blacklist.IsAllowed(value, false)
                                 select key);

            searchList.itemsSource = searchItems;
        }
    }
}