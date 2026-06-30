using System.Collections.Generic;
using System.Linq;

namespace UniversityLibrarySystem.Validation
{
    public class ValidationResult
    {
        private readonly List<string> _errors = new List<string>();

        public bool IsValid
        {
            get
            {
                return !_errors.Any();
            }
        }

        public IReadOnlyList<string> Errors
        {
            get
            {
                return _errors.AsReadOnly();
            }
        }

        public void AddError(string message)
        {
            if (!string.IsNullOrWhiteSpace(message))
                _errors.Add(message);
        }

        public string GetErrorMessage()
        {
            return string.Join("\n", _errors);
        }

        public static ValidationResult Success()
        {
            return new ValidationResult();
        }
    }
}