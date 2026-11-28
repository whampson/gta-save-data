using System;

namespace GTASaveData
{
    /// <summary>
    /// Instructs the <see cref="SaveDataAttribute"/> source generator to use
    /// the specified name for the generated public, change-notifying property
    /// that backs the annotated field, instead of inferring it from the field
    /// name.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
    public sealed class SaveDataPropertyNameAttribute : Attribute
    {
        public SaveDataPropertyNameAttribute(string name)
        {
            Name = name;
        }

        public string Name { get; }
    }
}
