using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonDataLifecycleManager.Core;
using AmazonDataLifecycleManager.Core.Exceptions;
using AmazonDataLifecycleManager.Core.Models;
using AmazonDataLifecycleManager.Core.Request;
using AmazonDataLifecycleManager.Core.Response;
using AmazonDataLifecycleManager.Errors;
using AmazonDataLifecycleManager.Models;
using AmazonDataLifecycleManager.Requests.LifecyclePolicies;

namespace AmazonDataLifecycleManager.Api;

public sealed class LifecyclePolicies
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal LifecyclePolicies(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Lifecycle Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateLifecyclePolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateLifecyclePolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an Amazon Data Lifecycle Manager lifecycle policy. Amazon Data Lifecycle Manager supports the following policy types: Custom EBS snapshot policy Custom EBS-backed AMI policy Cross-account copy event policy Default policy for EBS snapshots Default policy for EBS-backed AMIs For more information, see Default policies vs custom policies. If you create a default policy, you can specify the request parameters either in the request body, or in the PolicyDetails request structure, but not both.
    /// </remarks>
    public Task<CreateLifecyclePolicyResponse> CreateLifecyclePolicy(CreateLifecyclePolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policies"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateLifecyclePolicyResponse>(),
            CreateLifecyclePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Lifecycle Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateLifecyclePolicyResponse"/> of <see cref="CreateLifecyclePolicyError"/> instance.</returns>
    /// <remarks>
    /// Creates an Amazon Data Lifecycle Manager lifecycle policy. Amazon Data Lifecycle Manager supports the following policy types: Custom EBS snapshot policy Custom EBS-backed AMI policy Cross-account copy event policy Default policy for EBS snapshots Default policy for EBS-backed AMIs For more information, see Default policies vs custom policies. If you create a default policy, you can specify the request parameters either in the request body, or in the PolicyDetails request structure, but not both.
    /// </remarks>
    public Task<ApiResult<CreateLifecyclePolicyResponse, CreateLifecyclePolicyError>> CreateLifecyclePolicyAsResult(CreateLifecyclePolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policies"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateLifecyclePolicyResponse>(),
            CreateLifecyclePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Lifecycle Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteLifecyclePolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the specified lifecycle policy and halts the automated operations that the policy specified. For more information about deleting a policy, see Delete lifecycle policies.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteLifecyclePolicy(DeleteLifecyclePolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policies/{PolicyId}"),
            [new TemplateParam("PolicyId", request.PolicyId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteLifecyclePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Lifecycle Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteLifecyclePolicyError"/> instance.</returns>
    /// <remarks>
    /// Deletes the specified lifecycle policy and halts the automated operations that the policy specified. For more information about deleting a policy, see Delete lifecycle policies.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteLifecyclePolicyError>> DeleteLifecyclePolicyAsResult(DeleteLifecyclePolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policies/{PolicyId}"),
            [new TemplateParam("PolicyId", request.PolicyId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteLifecyclePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lifecycle Policies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetLifecyclePoliciesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLifecyclePoliciesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets summary information about all or the specified data lifecycle policies. To get complete information about a policy, use GetLifecyclePolicy.
    /// </remarks>
    public Task<GetLifecyclePoliciesResponse> GetLifecyclePolicies(GetLifecyclePoliciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policies"),
            [],
            [
                new Param("policyIds", request.PolicyIds),
                new Param("state", request.State),
                new Param("resourceTypes", request.ResourceTypes),
                new Param("targetTags", request.TargetTags),
                new Param("tagsToAdd", request.TagsToAdd),
                new Param("defaultPolicyType", request.DefaultPolicyType),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetLifecyclePoliciesResponse>(),
            GetLifecyclePoliciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lifecycle Policies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetLifecyclePoliciesResponse"/> of <see cref="GetLifecyclePoliciesError"/> instance.</returns>
    /// <remarks>
    /// Gets summary information about all or the specified data lifecycle policies. To get complete information about a policy, use GetLifecyclePolicy.
    /// </remarks>
    public Task<ApiResult<GetLifecyclePoliciesResponse, GetLifecyclePoliciesError>> GetLifecyclePoliciesAsResult(GetLifecyclePoliciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policies"),
            [],
            [
                new Param("policyIds", request.PolicyIds),
                new Param("state", request.State),
                new Param("resourceTypes", request.ResourceTypes),
                new Param("targetTags", request.TargetTags),
                new Param("tagsToAdd", request.TagsToAdd),
                new Param("defaultPolicyType", request.DefaultPolicyType),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetLifecyclePoliciesResponse>(),
            GetLifecyclePoliciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lifecycle Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetLifecyclePolicyResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetLifecyclePolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets detailed information about the specified lifecycle policy.
    /// </remarks>
    public Task<GetLifecyclePolicyResponse> GetLifecyclePolicy(GetLifecyclePolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policies/{PolicyId}"),
            [new TemplateParam("PolicyId", request.PolicyId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetLifecyclePolicyResponse>(),
            GetLifecyclePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Lifecycle Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetLifecyclePolicyResponse"/> of <see cref="GetLifecyclePolicyError"/> instance.</returns>
    /// <remarks>
    /// Gets detailed information about the specified lifecycle policy.
    /// </remarks>
    public Task<ApiResult<GetLifecyclePolicyResponse, GetLifecyclePolicyError>> GetLifecyclePolicyAsResult(GetLifecyclePolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policies/{PolicyId}"),
            [new TemplateParam("PolicyId", request.PolicyId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetLifecyclePolicyResponse>(),
            GetLifecyclePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Lifecycle Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateLifecyclePolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the specified lifecycle policy. For more information about updating a policy, see Modify lifecycle policies.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateLifecyclePolicy(UpdateLifecyclePolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/policies/{PolicyId}"),
            [new TemplateParam("PolicyId", request.PolicyId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateLifecyclePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Lifecycle Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateLifecyclePolicyError"/> instance.</returns>
    /// <remarks>
    /// Updates the specified lifecycle policy. For more information about updating a policy, see Modify lifecycle policies.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateLifecyclePolicyError>> UpdateLifecyclePolicyAsResult(UpdateLifecyclePolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/policies/{PolicyId}"),
            [new TemplateParam("PolicyId", request.PolicyId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateLifecyclePolicyError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
