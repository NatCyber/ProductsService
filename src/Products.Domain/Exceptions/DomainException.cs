namespace Products.Domain.Exceptions;

public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message) { }
}

public sealed class DuplicateProductException : DomainException
{
    public DuplicateProductException(string name) : base($"Product with name '{name}' already exists.") { }
}

public sealed class ProductNotFoundException : DomainException
{
    public ProductNotFoundException(Guid id) : base($"Product with ID '{id}' was not found.") { }
}
