using System.ComponentModel.DataAnnotations;

namespace DemoIs2.Validators
{
    [AttributeUsage(AttributeTargets.Class)]
    public class RequireOneOfAttribute(params string[] properties) : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            return properties.Any(p => 
                value?.GetType().GetProperty(p)?.GetValue(value) != null
            );
        }
    }
}
