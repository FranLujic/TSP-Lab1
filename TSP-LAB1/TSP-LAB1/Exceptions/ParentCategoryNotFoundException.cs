namespace TSP_LAB1.Exceptions;

public sealed class ParentCategoryNotFoundException : Exception
{
    public ParentCategoryNotFoundException(int parentCategoryId)
        : base($"Parent category with ID {parentCategoryId} was not found.")
    {
    }
}