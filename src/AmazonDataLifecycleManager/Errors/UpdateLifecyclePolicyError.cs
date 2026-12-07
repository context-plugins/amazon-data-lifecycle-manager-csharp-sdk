using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonDataLifecycleManager.Core.ErrorResponse;
using AmazonDataLifecycleManager.Core.Models;
using AmazonDataLifecycleManager.Models;

namespace AmazonDataLifecycleManager.Errors;

public sealed class UpdateLifecyclePolicyError : ApiError
{
    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<InvalidRequestException> _invalidRequestExceptionValue;

    private readonly Optional<LimitExceededException> _limitExceededExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private UpdateLifecyclePolicyError(Optional<InternalServerException> internalServerExceptionValue,
        Optional<InvalidRequestException> invalidRequestExceptionValue,
        Optional<LimitExceededException> limitExceededExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _internalServerExceptionValue = internalServerExceptionValue;
        _invalidRequestExceptionValue = invalidRequestExceptionValue;
        _limitExceededExceptionValue = limitExceededExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
    }

    private static UpdateLifecyclePolicyError AsInternalServerException(InternalServerException value) =>
        new(Optional<InternalServerException>.Some(value), default, default, default, default);

    private static UpdateLifecyclePolicyError AsInvalidRequestException(InvalidRequestException value) =>
        new(default, Optional<InvalidRequestException>.Some(value), default, default, default);

    private static UpdateLifecyclePolicyError AsLimitExceededException(LimitExceededException value) =>
        new(default, default, Optional<LimitExceededException>.Some(value), default, default);

    private static UpdateLifecyclePolicyError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, Optional<ResourceNotFoundException>.Some(value), default);

    private static UpdateLifecyclePolicyError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public bool TryGetInvalidRequestException([NotNullWhen(true)] out InvalidRequestException? value) =>
        _invalidRequestExceptionValue.TryGetValue(out value);

    public bool TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value) =>
        _limitExceededExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InternalServerException, TResult> onInternalServerException,
        Func<InvalidRequestException, TResult> onInvalidRequestException,
        Func<LimitExceededException, TResult> onLimitExceededException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetInvalidRequestException(out var invalidRequestExceptionValue) => onInvalidRequestException(
                invalidRequestExceptionValue),
            _ when TryGetLimitExceededException(out var limitExceededExceptionValue) => onLimitExceededException(
                limitExceededExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateLifecyclePolicyError)} holds no value.")
        };

    public void Match(Action<InternalServerException> onInternalServerException,
        Action<InvalidRequestException> onInvalidRequestException,
        Action<LimitExceededException> onLimitExceededException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<RawError> otherwise)
    {
        if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetInvalidRequestException(out var invalidRequestExceptionValue)) onInvalidRequestException(
            invalidRequestExceptionValue);
        else if (TryGetLimitExceededException(out var limitExceededExceptionValue)) onLimitExceededException(
            limitExceededExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateLifecyclePolicyError)} holds no value.");
    }

    private static Task<UpdateLifecyclePolicyError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidRequestException>().As(AsInvalidRequestException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            429 => response.Json<LimitExceededException>().As(AsLimitExceededException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateLifecyclePolicyError> Response { get; } = new(Create);
}
