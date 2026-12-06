# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonAuroraDsqlClient](src/AmazonAuroraDsql/AmazonAuroraDsqlClient.cs)

## Clusters

> Source: [Clusters](src/AmazonAuroraDsql/Api/Clusters.cs)

<details>
<summary><code>Task&lt;CreateClusterOutput&gt; CreateCluster(CreateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The CreateCluster API allows you to create both single-Region clusters and multi-Region clusters. With the addition of the multiRegionProperties parameter, you can create a cluster with witness Region support and establish peer relationships with clusters in other Regions during creation. Creating multi-Region clusters requires additional IAM permissions beyond those needed for single-Region clusters, as detailed in the Required permissions section below. Required permissions dsql:CreateCluster Required to create a cluster. Resources: arn:aws:dsql:region:account-id:cluster/* dsql:TagResource Permission to add tags to a resource. Resources: arn:aws:dsql:region:account-id:cluster/* dsql:PutMultiRegionProperties Permission to configure multi-Region properties for a cluster. Resources: arn:aws:dsql:region:account-id:cluster/* dsql:AddPeerCluster When specifying multiRegionProperties.clusters, permission to add peer clusters. Resources: Local cluster: arn:aws:dsql:region:account-id:cluster/* Each peer cluster: exact ARN of each specified peer cluster dsql:PutWitnessRegion When specifying multiRegionProperties.witnessRegion, permission to set a witness Region. This permission is checked

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.CreateCluster(new CreateClusterRequest
    {
        Body = new ClusterRequest
        {
            DeletionProtectionEnabled = false,
            Tags = new Dictionary<string, string> { ["MyKey"] = "MyValue" },
        },
    });
    // TODO: Handle 'response' of type CreateClusterOutput
}
catch (ApiException<CreateClusterError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateClusterRequest](src/AmazonAuroraDsql/Requests/Clusters/CreateClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateClusterOutput](src/AmazonAuroraDsql/Models/CreateClusterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuroraDsql/Core/Exceptions/ApiException.cs)&lt;[CreateClusterError](src/AmazonAuroraDsql/Errors/CreateClusterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteClusterOutput&gt; DeleteCluster(DeleteClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a cluster in Amazon Aurora DSQL.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.DeleteCluster(new DeleteClusterRequest { Identifier = "some example string" });
    // TODO: Handle 'response' of type DeleteClusterOutput
}
catch (ApiException<DeleteClusterError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteClusterRequest](src/AmazonAuroraDsql/Requests/Clusters/DeleteClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteClusterOutput](src/AmazonAuroraDsql/Models/DeleteClusterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuroraDsql/Core/Exceptions/ApiException.cs)&lt;[DeleteClusterError](src/AmazonAuroraDsql/Errors/DeleteClusterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClusterOutput&gt; GetCluster(GetClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.GetCluster(new GetClusterRequest { Identifier = "some example string" });
    // TODO: Handle 'response' of type GetClusterOutput
}
catch (ApiException<GetClusterError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClusterRequest](src/AmazonAuroraDsql/Requests/Clusters/GetClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClusterOutput](src/AmazonAuroraDsql/Models/GetClusterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuroraDsql/Core/Exceptions/ApiException.cs)&lt;[GetClusterError](src/AmazonAuroraDsql/Errors/GetClusterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListClustersOutput&gt; ListClusters(ListClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a list of clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.ListClusters(new ListClustersRequest());
    // TODO: Handle 'response' of type ListClustersOutput
}
catch (ApiException<ListClustersError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListClustersRequest](src/AmazonAuroraDsql/Requests/Clusters/ListClustersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListClustersOutput](src/AmazonAuroraDsql/Models/ListClustersOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuroraDsql/Core/Exceptions/ApiException.cs)&lt;[ListClustersError](src/AmazonAuroraDsql/Errors/ListClustersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTagsForResourceOutput&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of the tags for a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceOutput
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonAuroraDsql/Requests/Clusters/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceOutput](src/AmazonAuroraDsql/Models/ListTagsForResourceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuroraDsql/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonAuroraDsql/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tags a resource with a map of key and value pairs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.TagResource(new TagResourceRequest
    {
        ResourceArn = "some example string",
        Body = new TagsRequest { Tags = new Dictionary<string, string> { ["MyKey"] = "MyValue" } },
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonAuroraDsql/Requests/Clusters/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonAuroraDsql/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonAuroraDsql/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a tag from a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonAuroraDsql/Requests/Clusters/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonAuroraDsql/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonAuroraDsql/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateClusterOutput&gt; UpdateCluster(UpdateClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The UpdateCluster API allows you to modify both single-Region and multi-Region cluster configurations. With the multiRegionProperties parameter, you can add or modify witness Region support and manage peer relationships with clusters in other Regions. Note that updating multi-Region clusters requires additional IAM permissions beyond those needed for standard cluster updates, as detailed in the Permissions section. Required permissions dsql:UpdateCluster Permission to update a DSQL cluster. Resources: arn:aws:dsql:region:account-id:cluster/cluster-id dsql:PutMultiRegionProperties Permission to configure multi-Region properties for a cluster. Resources: arn:aws:dsql:region:account-id:cluster/cluster-id dsql:GetCluster Permission to retrieve cluster information. Resources: arn:aws:dsql:region:account-id:cluster/cluster-id dsql:AddPeerCluster Permission to add peer clusters. Resources: Local cluster: arn:aws:dsql:region:account-id:cluster/cluster-id Each peer cluster: exact ARN of each specified peer cluster dsql:RemovePeerCluster Permission to remove peer clusters. When you list peer clusters in multiRegionProperties.clusters, you need this permission for each current peer cluster th

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clusters.UpdateCluster(new UpdateClusterRequest
    {
        Identifier = "some example string",
        Body = new ClusterRequestUpdateCluster { DeletionProtectionEnabled = false },
    });
    // TODO: Handle 'response' of type UpdateClusterOutput
}
catch (ApiException<UpdateClusterError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateClusterRequest](src/AmazonAuroraDsql/Requests/Clusters/UpdateClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateClusterOutput](src/AmazonAuroraDsql/Models/UpdateClusterOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuroraDsql/Core/Exceptions/ApiException.cs)&lt;[UpdateClusterError](src/AmazonAuroraDsql/Errors/UpdateClusterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonAuroraDsql/Api/Operations.cs)

<details>
<summary><code>Task&lt;GetVpcEndpointServiceNameOutput&gt; GetVpcEndpointServiceName(GetVpcEndpointServiceNameRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the VPC endpoint service name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetVpcEndpointServiceName(new GetVpcEndpointServiceNameRequest
    {
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetVpcEndpointServiceNameOutput
}
catch (ApiException<GetVpcEndpointServiceNameError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetVpcEndpointServiceNameRequest](src/AmazonAuroraDsql/Requests/Operations/GetVpcEndpointServiceNameRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetVpcEndpointServiceNameOutput](src/AmazonAuroraDsql/Models/GetVpcEndpointServiceNameOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuroraDsql/Core/Exceptions/ApiException.cs)&lt;[GetVpcEndpointServiceNameError](src/AmazonAuroraDsql/Errors/GetVpcEndpointServiceNameError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Policy

> Source: [Policy](src/AmazonAuroraDsql/Api/Policy.cs)

<details>
<summary><code>Task&lt;DeleteClusterPolicyOutput&gt; DeleteClusterPolicy(DeleteClusterPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the resource-based policy attached to a cluster. This removes all access permissions defined by the policy, reverting to default access controls.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.DeleteClusterPolicy(new DeleteClusterPolicyRequest
    {
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type DeleteClusterPolicyOutput
}
catch (ApiException<DeleteClusterPolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteClusterPolicyRequest](src/AmazonAuroraDsql/Requests/Policy/DeleteClusterPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteClusterPolicyOutput](src/AmazonAuroraDsql/Models/DeleteClusterPolicyOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuroraDsql/Core/Exceptions/ApiException.cs)&lt;[DeleteClusterPolicyError](src/AmazonAuroraDsql/Errors/DeleteClusterPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetClusterPolicyOutput&gt; GetClusterPolicy(GetClusterPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the resource-based policy document attached to a cluster. This policy defines the access permissions and conditions for the cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.GetClusterPolicy(new GetClusterPolicyRequest
    {
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type GetClusterPolicyOutput
}
catch (ApiException<GetClusterPolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClusterPolicyRequest](src/AmazonAuroraDsql/Requests/Policy/GetClusterPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetClusterPolicyOutput](src/AmazonAuroraDsql/Models/GetClusterPolicyOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuroraDsql/Core/Exceptions/ApiException.cs)&lt;[GetClusterPolicyError](src/AmazonAuroraDsql/Errors/GetClusterPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutClusterPolicyOutput&gt; PutClusterPolicy(PutClusterPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches a resource-based policy to a cluster. This policy defines access permissions and conditions for the cluster, allowing you to control which principals can perform actions on the cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.PutClusterPolicy(new PutClusterPolicyRequest
    {
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type PutClusterPolicyOutput
}
catch (ApiException<PutClusterPolicyError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutClusterPolicyRequest](src/AmazonAuroraDsql/Requests/Policy/PutClusterPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutClusterPolicyOutput](src/AmazonAuroraDsql/Models/PutClusterPolicyOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuroraDsql/Core/Exceptions/ApiException.cs)&lt;[PutClusterPolicyError](src/AmazonAuroraDsql/Errors/PutClusterPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Stream

> Source: [Stream](src/AmazonAuroraDsql/Api/Stream.cs)

<details>
<summary><code>Task&lt;CreateStreamOutput&gt; CreateStream(CreateStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new change data capture (CDC) stream for a cluster. The stream captures database changes and delivers them to the specified target destination. Required permissions dsql:CreateStream Permission to create a new stream. Resources: arn:aws:dsql:region:account-id:cluster/cluster-id iam:PassRole Permission to pass the IAM role specified in the target definition to the service. Resources: ARN of the IAM role specified in targetDefinition.kinesis.roleArn kms:Decrypt Required when the cluster uses a customer managed KMS key (CMK). Permission to decrypt data using the cluster's CMK. Resources: ARN of the KMS key used by the cluster

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Stream.CreateStream(new CreateStreamRequest
    {
        ClusterIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type CreateStreamOutput
}
catch (ApiException<CreateStreamError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStreamRequest](src/AmazonAuroraDsql/Requests/Stream/CreateStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateStreamOutput](src/AmazonAuroraDsql/Models/CreateStreamOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuroraDsql/Core/Exceptions/ApiException.cs)&lt;[CreateStreamError](src/AmazonAuroraDsql/Errors/CreateStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteStreamOutput&gt; DeleteStream(DeleteStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a stream from a cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Stream.DeleteStream(new DeleteStreamRequest
    {
        ClusterIdentifier = "some example string",
        StreamIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type DeleteStreamOutput
}
catch (ApiException<DeleteStreamError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteStreamRequest](src/AmazonAuroraDsql/Requests/Stream/DeleteStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteStreamOutput](src/AmazonAuroraDsql/Models/DeleteStreamOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuroraDsql/Core/Exceptions/ApiException.cs)&lt;[DeleteStreamError](src/AmazonAuroraDsql/Errors/DeleteStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetStreamOutput&gt; GetStream(GetStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a stream.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Stream.GetStream(new GetStreamRequest
    {
        ClusterIdentifier = "some example string",
        StreamIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type GetStreamOutput
}
catch (ApiException<GetStreamError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStreamRequest](src/AmazonAuroraDsql/Requests/Stream/GetStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetStreamOutput](src/AmazonAuroraDsql/Models/GetStreamOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuroraDsql/Core/Exceptions/ApiException.cs)&lt;[GetStreamError](src/AmazonAuroraDsql/Errors/GetStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListStreamsOutput&gt; ListStreams(ListStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a list of streams for a cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Stream.ListStreams(new ListStreamsRequest
    {
        ClusterIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListStreamsOutput
}
catch (ApiException<ListStreamsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStreamsRequest](src/AmazonAuroraDsql/Requests/Stream/ListStreamsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListStreamsOutput](src/AmazonAuroraDsql/Models/ListStreamsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuroraDsql/Core/Exceptions/ApiException.cs)&lt;[ListStreamsError](src/AmazonAuroraDsql/Errors/ListStreamsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

