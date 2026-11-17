using System;

namespace GTASaveData
{
    /// <summary>
    /// Instructs the <see cref="SaveDataAttribute"/> source generator to compare
    /// the annotated field for equality and hashing by invoking the named
    /// parameterless instance method on the field's value, instead of using the
    /// raw value.
    /// </summary>
    /// <remarks>
    /// This is intended for fields whose stored value is different than the
    /// value accessible via the public property.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
    public sealed class SaveDataCompareAttribute : Attribute
    {
        public SaveDataCompareAttribute(string methodName)
        {
            MethodName = methodName;
        }

        public string MethodName { get; }
    }
}
