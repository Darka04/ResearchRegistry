namespace ResearchRegistry.Api.Infrastructure;

/// <summary>Ресурс не найден (HTTP 404).</summary>
public class NotFoundException(string message) : Exception(message);

/// <summary>Нарушена уникальность или состояние ресурса (HTTP 409).</summary>
public class ConflictException(string message) : Exception(message);

/// <summary>Запрос нарушает бизнес-правило (HTTP 400).</summary>
public class BadRequestException(string message) : Exception(message);
