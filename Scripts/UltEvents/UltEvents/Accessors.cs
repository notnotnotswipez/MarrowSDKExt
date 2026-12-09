// UltEvents // https://kybernetik.com.au/ultevents // Copyright 2021-2024 Kybernetik //

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member.

using Newtonsoft.Json.Linq;
using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UltEvents
{
    public static class Accessors
    {
        //Added by Cam for additional data access support for modders.

        public static bool Contains(string s, string value)
            => s.Contains(value);
        public static string[] Split(string s, string separator)
            => s.Split(separator);
        public static string[] Split(string s, string[] separator)
            => s.Split(separator, StringSplitOptions.None);
        public static string Replace(string s, string oldValue, string newValue)
            => s.Replace(oldValue, newValue);

        public static float GetX(Vector2 v)
            => v.x;
        public static float GetY(Vector2 v)
            => v.y;

        public static float GetX(Vector3 v)
            => v.x;
        public static float GetY(Vector3 v)
            => v.y;
        public static float GetZ(Vector3 v)
            => v.z;

        public static float GetX(Quaternion q)
            => q.x;
        public static float GetY(Quaternion q)
            => q.y;
        public static float GetZ(Quaternion q)
            => q.z;
        public static float GetW(Quaternion q)
            => q.w;
        public static float GetAngle(Quaternion q)
        {
            q.ToAngleAxis(out float angle, out Vector3 _);
            return angle;
        }
        public static Vector3 GetAxis(Quaternion q)
        {
            q.ToAngleAxis(out float _, out Vector3 axis);
            return axis;
        }

        public static float Evalute(AnimationCurve curve, float time)
        {
            return curve.Evaluate(time);
        }

        public static Transform GetParent(Transform t)
            => t.parent;
        public static Transform Find(Transform t, string name)
            => t.Find(name);

        public static Transform GetTransform(GameObject go)
            => go.transform;

        public static Transform GetTransform(Component c)
            => c.transform;
        public static GameObject GetGameObject(Transform t)
            => t.gameObject;
        public static GameObject GetGameObject(Component c)
            => c.gameObject;

        public static Component GetComponent(Object obj, string type)
        {
            if (obj is GameObject go)
                return go.GetComponent(type);
            else if (obj is Component c)
                return c.GetComponent(type);
            return null;
        }

        public static object GetArrayElement(Array arr, int i)
            => arr.GetValue(i);
        public static void SetArrayElement(Array arr, int index, object obj)
            => arr.SetValue(obj, index);

        public static JToken ParseJSON(string json)
        {
            return JToken.Parse(json);
        }
        public static JToken GetJSONData(JToken json, string key)
        {
            if (json == null)
                return null;

            return json[key];
        }
        public static void SetJSONData(JToken json, string key, string obj)
        {
            if (json == null)
                return;

            json[key] = obj;
        }
    }
}