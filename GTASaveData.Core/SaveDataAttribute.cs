using System;

namespace GTASaveData
{
    /// <summary>
    /// Marks a <see cref="SaveDataObject"/> for source generation of its
    /// equality, hash code, copy constructor, and deep-clone members.
    /// </summary>
    /// <remarks>
    /// The generated members are produced by the <c>GTASaveData.Generators</c>
    /// source generator. The annotated type must be declared <c>partial</c>
    /// and must not declare its own copy constructor,
    /// <see cref="object.Equals(object)"/>, <c>Equals(T)</c>,
    /// <see cref="object.GetHashCode"/>, or <c>DeepClone</c> methods, as those
    /// are provided by the generator.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public sealed class SaveDataAttribute : Attribute
    { }
}
