using System;
using System.Collections.Generic;
using Debug = UnityEngine.Debug;

namespace UltEvents
{
    //Added by Cam to block potentially super spicy things
    internal static class Blacklist
    {
        private static readonly Dictionary<Type, bool> cache = new();

        private static bool spicyLog
#if DEBUG
            = true
#endif
            ;

        private static readonly HashSet<string> types = new()
        {
            "Interop",
            "Interop+Advapi32",
            "Interop+BCrypt",
            "Interop+Checker",
            "Interop+Kernel32",
            "Interop+NtDll",
            "Interop+User32",
            "OVRPlugin",
            "SLZ.Marrow.DelegateExtensions",
            "SLZ.Marrow.Utilities.SerializableType",
            "System.Activator",
            "System.AppDomain",
            "System.Delegate",
            "System.Environment",
            "System.Fuzzies",
            "System.IntPtr",
            "System.LazyHelper",
            "System.MulticastDelegate",
            "System.RuntimeFieldHandle",
            "System.RuntimeMethodHandle",
            "System.RuntimeType",
            "System.RuntimeTypeHandle",
            "System.SecurityUtils",
            "System.Solutions",
            "System.UIntPtr",
            "System.Type",
            "System.TypedReference",
			"UltEvents.ArrayCache`1[[System.Type, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]]",
            "UltEvents.Blacklist", //No evil allowed
            "UltEvents.PersistentArgument",
            "UltEvents.PersistentCall",
            "UltEvents.ReflectionCache",
            "UnityEngine.AI.HAL",
            "UnityEngine.AndroidReflection",
            "UnityEngine.AndroidJavaClass",
            "UnityEngine.AndroidJavaObject",
            "UnityEngine.AndroidJavaProxy",
            "UnityEngine.AndroidJavaRunnableProxy",
            "UnityEngine.AndroidJNIHelper",
            "UnityEngine.AndroidJNI",
            "UnityEngine.AndroidJNISafe",
            "UnityEngine.Application",
            "UnityEngine.Cursor",
            "UnityEngine.Device.Application",
            "UnityEngine.GL",
            "UnityEngine.HotReloadDeserializer",
            "UnityEngine.Jobs.TransformAccessArray",
            "UnityEngine.Mesh+MeshData",
            "UnityEngine.Microphone",
            "UnityEngine.Screen",
            "UnityEngine.SetupCoroutine",
            "UnityEngine.Triangles",
            "UnityEngine.Trinkets",
            "UnityEngine.Types",
            "UnityEngine.WebCamTexture",
            "UnityEngine.WWW",
        };

        private static readonly string[] namespaces =
        {
            "Google.Protobuf",
            "Grpc",
            "Internal.Runtime",
            "Internal.IO",
            "Internal.Cryptography",
            "Internal.Threading",
            "Microsoft.Internal",
            "Microsoft.MixedReality",
            "Microsoft.Win32",
            "Mono",
            "MS.Internal",
            "Newtonsoft.Json",
            "Oculus",
            "SLZ.ModIO",
            "Steamworks",
            "System.ComponentModel",
            "System.Data",
            "System.Diagnostics",
            "System.Dynamic",
            "System.IO",
            "System.Linq",
            "System.Management",
            "System.Net",
            "System.Reflection",
            "System.Resources",
            "System.Runtime",
            "System.Security",
            "System.Threading",
            "System.Xml",
            "Unity.Burst",
            "Unity.Collections.LowLevel",
            "Unity.Curl",
            "Unity.Jobs",
            "Unity.Services",
            "Unity.VisualScripting",
            "UnityEngineInternal",
            "UnityEngine.Events",
            "UnityEngine.LowLevel",
            "UnityEngine.Networking",
            "UnityEngine.ResourceManagement.Util",
            "UnityEngine.Windows",
            "WebSocketSharp",
            "ZLogger",
        };

        internal static bool IsAllowed(Type type)
        {
            return IsAllowed(type, true);
        }

        internal static bool IsAllowed(Type type, bool log = true)
        {
            if (type == null)
                return false;

            if (!cache.TryGetValue(type, out bool allowed))
            {
                //Not already cached, check blacklist and cache value

                allowed = TypeAllowed(type);
                cache.Add(type, allowed);
            }

            if (!allowed && log)
                SpicyLog(type);

            return allowed;
        }

        private static bool TypeAllowed(Type type)
        {
            //Check if member's type is blacklisted
            if (types.Contains(type.FullName))
            {
                return false;
            }

            if (type.Namespace != null)
            {
                foreach (string spicyNamespace in namespaces)
                {
                    //Check if member's namespace is blacklisted (lowercase comparison)
                    if (type.Namespace.IndexOf(spicyNamespace, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        internal static void SpicyLog(Type type)
        {
            if (spicyLog)
            {
                Debug.LogError($"UltEvents: Ignoring spicy / blacklisted type attempted invoke. | {type.FullName}");
            }
        }
    }
}