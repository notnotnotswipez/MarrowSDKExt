// UltEvents // https://kybernetik.com.au/ultevents // Copyright 2021-2024 Kybernetik //

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace UltEvents
{
    public static class Reflectors
    {
        //Added by Cam for additional reflection / invoking helpers for modders. (Required for a significant amount of complex mods)

        public static Type TypeOfType => typeof(Type);

        private static readonly MethodInfo getFieldInfoMethod = typeof(Type).GetMethod("GetField", new Type[] { typeof(string), typeof(BindingFlags) });
        private static readonly MethodInfo fieldInfoGetValueMethod = typeof(FieldInfo).GetMethod("GetValue", new Type[] { typeof(object) });
        private static readonly MethodInfo fieldInfoSetValueMethod = typeof(FieldInfo).GetMethod("SetValue", new Type[] { typeof(object), typeof(object) });

        public static object Invoke(MethodInfo method)
        {
            return Invoke(method, null, null);
        }

        public static object Invoke(MethodInfo method, object target)
        {
            return Invoke(method, target, null);
        }

        public static object Invoke(MethodInfo method, object target, object[] parameters)
        {
            if (!Blacklist.IsAllowed(method.DeclaringType, false))
            {
                //Hotfix by Cam, detour / allow particular small ways older mods used now blacklisted entries for specific operations, related to field manipulation
                if(method == getFieldInfoMethod)
				{
					return GetField((Type)target, (string)parameters[0]);
				}
				else if (method == fieldInfoGetValueMethod)
                {
                    return GetFieldValue((FieldInfo)target, parameters[0]);
                }
                else if (method == fieldInfoSetValueMethod)
                {
                    SetFieldValue((FieldInfo)target, parameters[0], parameters[1]);
                    return null;
                }

                Blacklist.SpicyLog(method.DeclaringType);
                return null;
            }

            return method.Invoke(target, parameters);
        }

        public static MethodInfo GetMethod(Type type, string methodName)
        {
            return GetMethod(type, methodName, Type.EmptyTypes, Type.EmptyTypes);
        }

        public static MethodInfo GetMethod(Type type, string methodName, Type[] parameterTypes)
        {
            return GetMethod(type, methodName, parameterTypes, Type.EmptyTypes);
        }

        private static readonly HashSet<Type> whitelistedTypes = new() { typeof(Type), typeof(FieldInfo), typeof(BindingFlags), typeof(BindingFlags[]) };
        private static readonly HashSet<string> whitelistedMethodNames = new() { "GetField", "GetValue", "SetValue" };

        public static MethodInfo GetMethod(Type type, string methodName, Type[] parameterTypes, Type[] methodGenerics)
        {
            //Hotfix by Cam, allow selective field access for legacy mods
            if (!Blacklist.IsAllowed(type, false) && !(whitelistedTypes.Contains(type) && whitelistedMethodNames.Contains(methodName)))
            {
                Blacklist.SpicyLog(type);
                return null;
            }

            if (methodGenerics == null || methodGenerics.Length == 0)
            {
                return type.GetMethod(methodName, UltEventUtils.AnyAccessBindings, null, parameterTypes, null);
            }
            else
            {
                return type.GetMethods(UltEventUtils.AnyAccessBindings)
                             .First(m => m.Name == methodName
                                      && m.IsGenericMethodDefinition
                                      && m.GetGenericArguments().Length == methodGenerics.Length
                                      && m.GetParameters().Length == parameterTypes.Length
                                      && m.GetParameters().Zip(parameterTypes, (parameterInfo, parameterType) => parameterInfo.ParameterType.IsGenericMethodParameter || (parameterInfo.ParameterType == parameterType)).All(x => x))
                             .MakeGenericMethod(methodGenerics);
            }
        }

        public static MethodInfo[] GetMethods(Type type)
        {
            if (!Blacklist.IsAllowed(type))
                return null;

            return type.GetMethods(UltEventUtils.AnyAccessBindings);
        }

        public static FieldInfo GetField(Type type, string name)
        {
            if (!Blacklist.IsAllowed(type))
                return null;

            return type.GetField(name, UltEventUtils.AnyAccessBindings);
        }

        public static FieldInfo[] GetFields(Type type)
        {
            if (!Blacklist.IsAllowed(type))
                return null;

            return type.GetFields(UltEventUtils.AnyAccessBindings);
        }

        public static object GetFieldValue(FieldInfo field, object obj)
        {
            if(!Blacklist.IsAllowed(field.DeclaringType))
                return null;

            return field.GetValue(obj);
        }

        public static void SetFieldValue(FieldInfo field, object obj, object value)
        {
			if(!Blacklist.IsAllowed(field.DeclaringType))
				return;

			field.SetValue(obj, value);
        }

        private static Dictionary<string, Type> typeCache = new();

        public static Type GetType(string typeName)
        {
            return GetType(typeName, true);
        }

        public static Type GetType(string typeName, bool throwOnError)
        {
            if (typeCache.TryGetValue(typeName, out Type type))
            {
                return type;
            }
            else
            {
                type = Type.GetType(typeName, throwOnError);

                //Hotfix by Cam, allow specific type gets for legacy mods
                if (!Blacklist.IsAllowed(type, false) && !whitelistedTypes.Contains(type))
                {
                    Blacklist.SpicyLog(type);
                    return null;
                }

                typeCache.Add(typeName, type);

                return type;
            }
        }

        public static Type MakeByRefType(Type type)
        {
            if (!Blacklist.IsAllowed(type))
                return null;

            return type.MakeByRefType();
        }

        public static Type MakeGenericType(Type type, Type[] typeArguments)
        {
            if (!Blacklist.IsAllowed(type))
                return null;

            return type.MakeGenericType(typeArguments);
        }

        public static object CreateInstance(Type type)
        {
            if (!Blacklist.IsAllowed(type))
                return null;

            return Activator.CreateInstance(type);
        }
        public static object CreateInstance(Type type, params object[] args)
        {
            if (!Blacklist.IsAllowed(type))
                return null;

            return Activator.CreateInstance(type, args);
        }


        //Hotfix related entries, resolving legacy mod calls for detouring
        internal static MethodInfo LegacyFindMethod(Type type, string methodName, Type[] parameterTypes, Type superDuperUsefulParameterNeededForSignature, bool tyHolaAndBugo)
        {
            return GetMethod(type, methodName, parameterTypes);
        }

        internal static Type LegacyGetType(string typeName, bool throwOnError, bool ignoreCase)
        {
            return GetType(typeName, throwOnError);
        }

        private static readonly BindingFlags[] bindAccess = new[] { UltEventUtils.AnyAccessBindings };
        private static readonly Type[] getMethodParams = new[] { typeof(string), typeof(BindingFlags) };
        private static readonly Type[] getFieldValueParams = new[] { typeof(object) };
        private static readonly Type[] setFieldValueParams = new[] { typeof(object), typeof(object) };
        private static readonly Type[] typeofTypeInArray = new[] { typeof(Type) };
        private static readonly string[] currentFieldGetName = new[] { string.Empty };
        internal static object LegacyDeserializeObject(string str, Type type)
        {
            if (type == typeof(BindingFlags[]))
                return bindAccess;
            if (type == typeof(string[]))
            {
                currentFieldGetName[0] = str[2..^2];
                return currentFieldGetName;
            }
            if (type == typeof(Type[]))
            {
                if (str == "[\"System.String, mscorlib\", \"System.Reflection.BindingFlags, mscorlib\"]")
                    return getMethodParams;
                if (str == "[\"System.Object, mscorlib\"]")
                    return getFieldValueParams;
                if (str == "[\"System.Object, mscorlib\", \"System.Object, mscorlib\"]")
                    return setFieldValueParams;
                if (str == "[\"System.Type, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089\"]")
                    return typeofTypeInArray;

                string[] typeStrs = str[1..^1].Split("\", \"", StringSplitOptions.RemoveEmptyEntries);
                if (typeStrs.Length > 0)
                {
                    typeStrs[0] = typeStrs[0][1..];
                    typeStrs[^1] = typeStrs[^1][..^1];
                }
                Type[] o = new Type[typeStrs.Length];

                for (int i = 0; i < typeStrs.Length; i++)
                    o[i] = GetType(typeStrs[i]);

                return o;
            }

            throw new NotImplementedException($"LegacyDeserializeObject() does not support {type.Name}!");
        }
    }
}