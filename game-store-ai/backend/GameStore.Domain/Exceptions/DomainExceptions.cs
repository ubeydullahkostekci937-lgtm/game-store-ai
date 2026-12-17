using System;

namespace GameStore.Domain.Exceptions;

/// <summary>
/// Bölüm 04 (Hata Yönetimi) taksonomisine uygun alan (domain) istisna hiyerarşisi.
/// 4xx beklenen hatalar ile 5xx beklenmeyen sistem hatalarının ayrıştırılmasını sağlar.
/// </summary>
public abstract class DomainException : Exception
{
    public string ErrorKind { get; }
    public int StatusCode { get; }

    protected DomainException(string errorKind, int statusCode, string message)
        : base(message)
    {
        ErrorKind = errorKind;
        StatusCode = statusCode;
    }
}

public sealed class ValidationException : DomainException
{
    public ValidationException(string message)
        : base("validation_error", 422, message) { }
}

public sealed class NotFoundException : DomainException
{
    public NotFoundException(string message)
        : base("not_found", 404, message) { }
}

public sealed class ConflictException : DomainException
{
    public ConflictException(string message)
        : base("conflict", 409, message) { }
}

public sealed class UnauthorizedDomainException : DomainException
{
    public UnauthorizedDomainException(string message)
        : base("unauthorized", 401, message) { }
}

public sealed class ForbiddenDomainException : DomainException
{
    public ForbiddenDomainException(string message)
        : base("forbidden", 403, message) { }
}
