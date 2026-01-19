namespace Pikcube.AddIns
{
    /// <summary>
    /// Exception thrown when attempting to assign a new value to an already initialized property or field
    /// </summary>
    /// <param name="propertyName">The property or field that was already initialized</param>
    public class HighlanderException(string propertyName) : Exception($"Attempted to assign value to {propertyName} after initial assignment")
    {
        /// <summary>
        /// The property or field that was already initialized
        /// </summary>
        public string PropertyName { get; set; } = propertyName;
    }
}
