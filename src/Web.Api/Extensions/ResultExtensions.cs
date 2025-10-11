/*
 * -----------------------------------------------------------
 * File:     ResultExtensions.cs
 * Purpose:  Provides extension methods for Result pattern handling.
 * Author:   Dulanga Wimalagunasekara
 * Date:     05-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using SharedKernel;

namespace Web.Api.Extensions;

public static class ResultExtensions
{
    public static TOut Match<TOut>(
        this Result result,
        Func<TOut> onSuccess,
        Func<Result, TOut> onFailure)
    {
        return result.IsSuccess ? onSuccess() : onFailure(result);
    }

    public static TOut Match<TIn, TOut>(
        this Result<TIn> result,
        Func<TIn, TOut> onSuccess,
        Func<Result<TIn>, TOut> onFailure)
    {
        return result.IsSuccess ? onSuccess(result.Value) : onFailure(result);
    }
}
