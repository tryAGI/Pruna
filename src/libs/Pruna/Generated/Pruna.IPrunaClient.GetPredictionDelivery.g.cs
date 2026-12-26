#nullable enable

namespace Pruna
{
    public partial interface IPrunaClient
    {
        /// <summary>
        /// Download or retrieve a generated prediction artifact.
        /// </summary>
        /// <param name="deliveryPath"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Pruna.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> GetPredictionDeliveryAsync(
            string deliveryPath,
            global::Pruna.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download or retrieve a generated prediction artifact.
        /// </summary>
        /// <param name="deliveryPath"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Pruna.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> GetPredictionDeliveryAsStreamAsync(
            string deliveryPath,
            global::Pruna.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download or retrieve a generated prediction artifact.
        /// </summary>
        /// <param name="deliveryPath"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Pruna.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Pruna.AutoSDKHttpResponse<global::System.IO.Stream>> GetPredictionDeliveryAsStreamAsResponseAsync(
            string deliveryPath,
            global::Pruna.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download or retrieve a generated prediction artifact.
        /// </summary>
        /// <param name="deliveryPath"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::Pruna.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> GetPredictionDeliveryWriteToAsync(
            string deliveryPath,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::Pruna.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download or retrieve a generated prediction artifact.
        /// </summary>
        /// <param name="deliveryPath"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Pruna.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Pruna.AutoSDKHttpResponse<byte[]>> GetPredictionDeliveryAsResponseAsync(
            string deliveryPath,
            global::Pruna.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}