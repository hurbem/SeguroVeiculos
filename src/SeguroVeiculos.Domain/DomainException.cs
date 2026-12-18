namespace SeguroVeiculos.Domain;

/// <summary>Violação de uma regra de negócio.</summary>
public sealed class DomainException(string message) : Exception(message);
