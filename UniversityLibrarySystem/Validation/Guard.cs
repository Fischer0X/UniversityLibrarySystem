namespace UniversityLibrarySystem.Validation
{
    public static class Guard
    {
        public static void Required(ValidationResult result, string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
                result.AddError(fieldName + " is required.");
        }

        public static void Positive(ValidationResult result, int value, string fieldName)
        {
            if (value <= 0)
                result.AddError(fieldName + " must be greater than zero.");
        }

        public static void NonNegative(ValidationResult result, decimal value, string fieldName)
        {
            if (value < 0)
                result.AddError(fieldName + " cannot be negative.");
        }
    }
}