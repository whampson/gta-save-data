using System;

namespace GTASaveData
{
    /// <summary>
    /// Prevents the <see cref="SaveDataAttribute"/> source generator from
    /// generating a public, change-notifying property for the annotated field.
    /// </summary>
    /// <remarks>
    /// Under normal circumstances, a field declared as
    /// <c>
    ///     private int m_myField0;
    /// </c>
    /// will cause the following property to be generated:
    /// <code>
    ///     public int MyField0
    ///     {
    ///         get { return m_myField0; }
    ///         set { m_myField0 = value; OnPropertyChanged(); }
    ///     }
    /// </code>
    /// This attribute prevents such property from being generated.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
    public sealed class SaveDataIgnoreAttribute : Attribute
    { }
}
