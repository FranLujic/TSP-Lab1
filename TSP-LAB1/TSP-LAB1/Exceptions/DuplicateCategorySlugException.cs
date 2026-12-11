namespace TSP_LAB1.Exceptions;

public sealed class DuplicateCategorySlugException : Exception
{
    public DuplicateCategorySlugException(string slug)
        : base($"Category with slug '{slug}' already exists.")
    {
    }
}