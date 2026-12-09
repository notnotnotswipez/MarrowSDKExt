// UltEvents // https://kybernetik.com.au/ultevents // Copyright 2021-2025 Kybernetik //

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member.

using UnityEngine;

namespace UltEvents
{
    /// <summary>
    /// Utility methods for <see cref="UltEvents"/> to call which execute primitive type operators which
    /// aren't normally callable because they're handled directly by IL Opcodes rather than actual methods.
    /// </summary>
    /// <remarks>
    /// Using these is not generally recommended because UltEvents isn't intended to be a visual scripting system.
    /// Setting up events to use them is very cumbersome so it's probably better to just write your own methods
    /// with whatever math you need.
    /// </remarks>
    public static class Operators
    {
        //Added many / heavily modified by Cam for modder's mathematics support

        public static bool Invert(bool value)
            => !value;
        public static bool And(bool a, bool b)
            => a && b;
        public static bool Or(bool a, bool b)
            => a || b;
        public static bool XOR(bool a, bool b)
            => a ^ b;
        public static bool Equals(bool a, bool b)
            => a == b;

        public static double Add(double a, double b)
            => a + b;
        public static double Subtract(double a, double b)
            => a - b;
        public static double Multiply(double a, double b)
            => a * b;
        public static double Divide(double a, double b)
            => a / b;
        public static double Mod(double a, double b)
            => a % b;
        public static bool Equals(double a, double b)
            => a == b;
        public static bool LessThan(double a, double b)
            => a < b;
        public static bool LessThanOrEqual(double a, double b)
            => a <= b;
        public static bool GreaterThan(double a, double b)
            => a > b;
        public static bool GreaterThanOrEqual(double a, double b)
            => a >= b;

        public static float Add(float a, float b)
            => a + b;
        public static float Subtract(float a, float b)
            => a - b;
        public static float Multiply(float a, float b)
            => a * b;
        public static float Divide(float a, float b)
            => a / b;
        public static float Mod(float a, float b)
            => a % b;
        public static bool Equals(float a, float b)
            => a == b;
        public static bool LessThan(float a, float b)
           => a < b;
        public static bool LessThanOrEqual(float a, float b)
            => a <= b;
        public static bool GreaterThan(float a, float b)
            => a > b;
        public static bool GreaterThanOrEqual(float a, float b)
            => a >= b;

        public static int Add(int a, int b)
            => a + b;
        public static int Subtract(int a, int b)
            => a - b;
        public static int Multiply(int a, int b)
            => a * b;
        public static int Divide(int a, int b)
            => a / b;
        public static int Mod(int a, int b)
            => a % b;
        public static bool Equals(int a, int b)
            => a == b;
        public static bool LessThan(int a, int b)
            => a < b;
        public static bool LessThanOrEqual(int a, int b)
            => a <= b;
        public static bool GreaterThan(int a, int b)
            => a > b;
        public static bool GreaterThanOrEqual(int a, int b)
            => a >= b;

        public static long Add(long a, long b)
            => a + b;
        public static long Subtract(long a, long b)
            => a - b;
        public static long Multiply(long a, long b)
            => a * b;
        public static long Divide(long a, long b)
            => a / b;
        public static long Mod(long a, long b)
            => a % b;
        public static bool Equals(long a, long b)
            => a == b;
        public static bool LessThan(long a, long b)
            => a < b;
        public static bool LessThanOrEqual(long a, long b)
            => a <= b;
        public static bool GreaterThan(long a, long b)
            => a > b;
        public static bool GreaterThanOrEqual(long a, long b)
            => a >= b;

        public static Vector2 Add(Vector2 a, Vector2 b)
            => a + b;
        public static Vector2 Subtract(Vector2 a, Vector2 b)
            => a - b;
        public static Vector2 Multiply(Vector2 a, Vector2 b)
            => new(a.x * b.x, a.y * b.y);
        public static Vector2 Multiply(Vector2 a, float b)
            => a * b;
        public static Vector2 Divide(Vector2 a, Vector2 b)
            => new(a.x / b.x, a.y / b.y);
        public static Vector2 Divide(Vector2 a, float b)
            => a / b;
        public static Vector2 Rotate(Quaternion q, Vector2 v)
            => q * v;
        public static bool Equals(Vector2 a, Vector2 b)
            => a == b;

        public static Vector3 Add(Vector3 a, Vector3 b)
            => a + b;
        public static Vector3 Subtract(Vector3 a, Vector3 b)
            => a - b;
        public static Vector3 Multiply(Vector3 a, Vector3 b)
            => new(a.x * b.x, a.y * b.y, a.z * b.z);
        public static Vector3 Multiply(Vector3 a, float b)
            => a * b;
        public static Vector3 Divide(Vector3 a, Vector3 b)
            => new(a.x / b.x, a.y / b.y, a.z / b.z);
        public static Vector3 Divide(Vector3 a, float b)
            => a / b;
        public static Vector3 Rotate(Quaternion q, Vector3 v)
            => q * v;
        public static bool Equals(Vector3 a, Vector3 b)
            => a == b;

        public static Quaternion Multiply(Quaternion a, Quaternion b)
            => a * b;
        public static bool Equals(Quaternion a, Quaternion b)
            => a == b;

        public static bool IsNull(object obj)
            => obj == null;
        public static object Ternary(bool condition, object trueObject, object falseObject)
            => condition ? trueObject : falseObject;
    }
}