using System.Data;
using System.Linq.Expressions;
using System.Reflection;

namespace Pikcube.AddIns;

/// <summary>
/// Wrapper allowing the passing of a property by reference
/// </summary>
/// <typeparam name="T">The type of the property</typeparam>
public class ReferenceProperty<T>
{
    private readonly Action<T> _setter;
    private readonly Func<T> _getter;

    /// <summary>
    /// Creates a reference property from a function that returns a property or field
    /// </summary>
    /// <param name="expr">Expression that returns a property or field</param>
    public ReferenceProperty(Expression<Func<T>> expr)
    {
        Type type = typeof(T);
        MemberExpression memberExpression = (MemberExpression)expr.Body;
        Expression? instanceExpression = memberExpression.Expression;
        ParameterExpression parameter = Expression.Parameter(type);

        switch (memberExpression.Member)
        {
            case PropertyInfo propertyInfo:
            {
                MethodInfo? setMethod = propertyInfo.GetSetMethod();
                _setter = setMethod is not null
                    ? Expression.Lambda<Action<T>>(Expression.Call(instanceExpression, setMethod, parameter), parameter).Compile()
                    : _ => throw new ReadOnlyException("Property is read only");
                    
                MethodInfo? getMethod = propertyInfo.GetGetMethod();
                _getter = getMethod is not null 
                    ? Expression.Lambda<Func<T>>(Expression.Call(instanceExpression, getMethod)).Compile()
                    : () => throw new AccessViolationException("Property is not readable");
                break;
            }
            case FieldInfo fieldInfo:
            {
                _setter = Expression.Lambda<Action<T>>(Expression.Assign(memberExpression, parameter), parameter).Compile();
                _getter = Expression.Lambda<Func<T>>(Expression.Field(instanceExpression, fieldInfo)).Compile();
                break;
            }
            default:
            {
                throw new ArgumentException("Expression must return a member of an instance");
            }
        }
    }

    /// <summary>
    /// Implicitly access the value method for getting a reference property's value
    /// </summary>
    /// <param name="referenceProperty">The property to unwrap</param>
    /// <returns></returns>
    public static implicit operator T(ReferenceProperty<T> referenceProperty) => referenceProperty.Value;


    /// <summary>
    /// The underlying wrapped property
    /// </summary>
    public T Value
    {
        get => _getter();
        set => _setter(value);
    }
}