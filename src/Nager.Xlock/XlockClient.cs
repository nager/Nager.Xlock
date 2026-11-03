using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Nager.Xlock.Helpers;
using Nager.Xlock.Models;
using System.Net;
using System.Net.Http.Json;

namespace Nager.Xlock
{
    /// <summary>
    /// Xlock Client
    /// </summary>
    public class XlockClient
    {
        private readonly ILogger<XlockClient> _logger;
        private readonly HttpClient _httpClient;

        /// <summary>
        /// Xlock Client
        /// </summary>
        /// <param name="httpClient"></param>
        /// <param name="apiKey"></param>
        /// <param name="apiEndpoint"></param>
        /// <param name="logger"></param>
        public XlockClient(
            HttpClient httpClient,
            string apiKey,
            string apiEndpoint = "https://api.xlock.app",
            ILogger<XlockClient>? logger = default)
        {
            logger ??= new NullLogger<XlockClient>();

            this._logger = logger;

            this._httpClient = httpClient;
            this._httpClient.BaseAddress = new Uri(apiEndpoint);
            this._httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"x-api-key:{apiKey}");
        }

        private FormUrlEncodedContent GetFormUrlEncodedContent(object model)
        {
            var dictionary = ObjectToDictionaryHelper.ToDictionary<string>(model);
            return new FormUrlEncodedContent(dictionary);
        }

        /// <summary>
        /// Returns all locks the requesting user has access to
        /// </summary>
        /// <param name="page"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<XlockResponse<Models.Lock[]>> GetLocksAsync(
            int page = 0,
            CancellationToken cancellationToken = default)
        {
            using var response = await this._httpClient.GetAsync($"/v1-getLockList?page={page}", cancellationToken);

            if (response.StatusCode == HttpStatusCode.RequestTimeout)
            {
                return new XlockResponse<Models.Lock[]>
                {
                    Status = XlockResponseStatus.Timeout
                };
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                var errorResponse = await response.Content.ReadFromJsonAsync<ErrorResponse>(cancellationToken);
                this._logger.LogError($"{nameof(GetLockLogsAsync)} - Status:{errorResponse?.Status} Details:{errorResponse?.Error}");

                return new XlockResponse<Models.Lock[]>
                {
                    Status = XlockResponseStatus.TemporaryError,
                    StatusMessage = $"{errorResponse?.Error}",
                };
            }

            if (response.IsSuccessStatusCode)
            {
                //var pagingResponseRaw = await response.Content.ReadAsStringAsync(cancellationToken);

                var pagingResponse = await response.Content.ReadFromJsonAsync<PagingResponse<LockRaw>>(cancellationToken);
                if (pagingResponse is null)
                {
                    return new XlockResponse<Models.Lock[]>
                    {
                        Status = XlockResponseStatus.TemporaryError,
                        StatusMessage = "No pagigng response",
                    };
                }

                if (pagingResponse.Status == 0) //0 = OK
                {
                    var lockRecords = pagingResponse.Data?.SelectMany(o => o).Select(o => new Models.Lock
                    {
                        Key = o.Key,
                        LockAlias = o.Value.LockAlias,
                        ElectricQuantity = o.Value.ElectricQuantity,
                        LockMac = o.Value.LockMac,
                        Admin = o.Value.Admin,
                        
                    }).ToArray();

                    return new XlockResponse<Models.Lock[]>
                    {
                        Status = XlockResponseStatus.Success,
                        Data = lockRecords,
                    };
                }
            }

            this._logger.LogError($"{nameof(GetLocksAsync)} - {response.StatusCode}");

            return new XlockResponse<Models.Lock[]>
            {
                Status = XlockResponseStatus.TemporaryError,
                StatusMessage = "Unknown failure",
            };
        }

        /// <summary>
        /// Creates a PIN valid inside time range
        /// </summary>
        /// <param name="lockId"></param>
        /// <param name="pinRequestIdentifier">Descriptive name of PIN entry</param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<PinInfo?> CreateTimeRangePinAsync(
            string lockId,
            string pinRequestIdentifier,
            DateTime startTime,
            DateTime endTime,
            CancellationToken cancellationToken = default)
        {
            var startTimeUnixTimestamp = new DateTimeOffset(startTime).ToUnixTimeMilliseconds();
            var endTimeUnixTimestamp = new DateTimeOffset(endTime).ToUnixTimeMilliseconds();

            var createRequest = new PinCreateRequest
            {
                LockId = lockId,
                Name = pinRequestIdentifier,
                Type = "3",
                StartTime = startTimeUnixTimestamp,
                EndTime = endTimeUnixTimestamp,
            };

            using var formContent = this.GetFormUrlEncodedContent(createRequest);
            using var response = await this._httpClient.PostAsync("/v1-createPIN", formContent, cancellationToken);

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                var errorResponse = await response.Content.ReadFromJsonAsync<ErrorResponse>(cancellationToken);
                this._logger.LogError($"{nameof(CreateTimeRangePinAsync)} - Status:{errorResponse?.Status} Details:{errorResponse?.Error}");
                return null;
            }

            if (response.IsSuccessStatusCode)
            {
                var pagingResponse = await response.Content.ReadFromJsonAsync<PagingResponse<PinInfo>>(cancellationToken);
                if (pagingResponse == null)
                {
                    return null;
                }

                if (pagingResponse.Status == 0) //0 = OK
                {
                    var arrayElement = pagingResponse.Data?.FirstOrDefault();
                    var keyValueElement = arrayElement?.FirstOrDefault();
                    return keyValueElement?.Value;
                }
            }

            this._logger.LogError($"{nameof(CreateTimeRangePinAsync)} - {response.StatusCode}");
            return null;
        }

        /// <summary>
        /// Creates a PIN valid One-Time
        /// </summary>
        /// <param name="lockId"></param>
        /// <param name="pinRequestIdentifier">Descriptive name of PIN entry</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<PinInfo?> CreateOneTimePinAsync(
            string lockId,
            string pinRequestIdentifier,
            CancellationToken cancellationToken = default)
        {
            var createRequest = new PinCreateRequest
            {
                LockId = lockId,
                Name = pinRequestIdentifier,
                Type = "1"
            };

            using var formContent = this.GetFormUrlEncodedContent(createRequest);
            using var response = await this._httpClient.PostAsync("/v1-createPIN", formContent, cancellationToken);

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                var errorResponse = await response.Content.ReadFromJsonAsync<ErrorResponse>(cancellationToken);
                this._logger.LogError($"{nameof(CreateOneTimePinAsync)} - Status:{errorResponse?.Status} Details:{errorResponse?.Error}");
                return null;
            }

            if (response.IsSuccessStatusCode)
            {
                var pagingResponse = await response.Content.ReadFromJsonAsync<PagingResponse<PinInfo>>(cancellationToken);
                if (pagingResponse is null)
                {
                    return null;
                }

                if (pagingResponse.Status == 0) //0 = OK
                {
                    var arrayElement = pagingResponse.Data?.FirstOrDefault();
                    var keyValueElement = arrayElement?.FirstOrDefault();
                    return keyValueElement?.Value;
                }
            }

            this._logger.LogError($"{nameof(CreateOneTimePinAsync)} - {response.StatusCode}");
            return null;
        }

        /// <summary>
        /// Get PINs of the given lock
        /// </summary>
        /// <param name="lockId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<PinInfo[]?> GetPinsAsync(
            string lockId,
            CancellationToken cancellationToken = default)
        {
            var manageRequest = new LockManageRequest
            {
                LockId = lockId,
                Operation = "2"
            };

            using var formContent = this.GetFormUrlEncodedContent(manageRequest);
            using var response = await this._httpClient.PostAsync("/v1-gatewayManagePIN", formContent, cancellationToken);

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                var errorResponse = await response.Content.ReadFromJsonAsync<ErrorResponse>(cancellationToken);
                this._logger.LogError($"{nameof(GetPinsAsync)} - Status:{errorResponse?.Status} Details:{errorResponse?.Error}");
                return null;
            }

            if (response.IsSuccessStatusCode)
            {
                var pagingResponse = await response.Content.ReadFromJsonAsync<PagingResponse<PinInfo>>(cancellationToken);
                if (pagingResponse is null)
                {
                    return null;
                }

                if (pagingResponse.Status == 0) //0 = OK
                {
                    return pagingResponse.Data?.SelectMany(o => o.Values).ToArray();
                }
            }

            this._logger.LogError($"{nameof(GetPinsAsync)} - {response.StatusCode}");
            return null;
        }

        /// <summary>
        /// Remove a PIN from the given lock
        /// </summary>
        /// <param name="lockId"></param>
        /// <param name="pin"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<XlockResponse<PinInfo[]>> RemovePinAsync(
            string lockId,
            string pin,
            CancellationToken cancellationToken = default)
        {
            var manageRequest = new LockManageRequest
            {
                LockId = lockId,
                Operation = "1",
                Pin = pin
            };

            using var formContent = this.GetFormUrlEncodedContent(manageRequest);
            using var response = await this._httpClient.PostAsync("/v1-gatewayManagePIN", formContent, cancellationToken);

            if (response.StatusCode == HttpStatusCode.RequestTimeout)
            {
                return new XlockResponse<PinInfo[]>
                {
                    Status = XlockResponseStatus.Timeout
                };
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                var errorResponse = await response.Content.ReadFromJsonAsync<ErrorResponse>(cancellationToken);
                this._logger.LogError($"{nameof(RemovePinAsync)} - Status:{errorResponse?.Status} Details:{errorResponse?.Error}");

                return new XlockResponse<PinInfo[]>
                {
                    Status = XlockResponseStatus.TemporaryError,
                    StatusMessage = $"{errorResponse?.Error}",
                };
            }

            if (response.IsSuccessStatusCode)
            {
                var pagingResponse = await response.Content.ReadFromJsonAsync<PagingResponse<PinInfo>>(cancellationToken);
                if (pagingResponse is null)
                {
                    return new XlockResponse<PinInfo[]>
                    {
                        Status = XlockResponseStatus.TemporaryError,
                        StatusMessage = "No pagigng response",
                    };
                }

                if (pagingResponse.Status == 0) //0 = OK
                {
                    var pinInfos = pagingResponse.Data?.SelectMany(o => o.Values).ToArray();

                    return new XlockResponse<PinInfo[]>
                    {
                        Status = XlockResponseStatus.Success,
                        Data = pinInfos,
                    };
                }
            }

            this._logger.LogError($"{nameof(RemovePinAsync)} - {response.StatusCode}");

            return new XlockResponse<PinInfo[]>
            {
                Status = XlockResponseStatus.TemporaryError,
                StatusMessage = "Unknown failure",
            };
        }

        /// <summary>
        /// Add a PIN to the given lock
        /// </summary>
        /// <param name="lockId"></param>
        /// <param name="pin"></param>
        /// <param name="name"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<XlockResponse<PinInfo[]>> AddCustomPinAsync(
            string lockId,
            string pin,
            string name,
            DateTime startTime,
            DateTime endTime,
            CancellationToken cancellationToken = default)
        {
            var startTimeUnixTimestamp = new DateTimeOffset(startTime).ToUnixTimeMilliseconds();
            var endTimeUnixTimestamp = new DateTimeOffset(endTime).ToUnixTimeMilliseconds();

            var manageRequest = new LockManageRequest
            {
                LockId = lockId,
                Operation = "0",
                Pin = pin,
                Name = name,
                StartTime = startTimeUnixTimestamp.ToString(),
                EndTime = endTimeUnixTimestamp.ToString()
            };

            using var formContent = this.GetFormUrlEncodedContent(manageRequest);
            using var response = await this._httpClient.PostAsync("/v1-gatewayManagePIN", formContent, cancellationToken);

            if (response.StatusCode == HttpStatusCode.RequestTimeout)
            {
                return new XlockResponse<PinInfo[]>
                {
                    Status = XlockResponseStatus.Timeout
                };
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                var errorResponse = await response.Content.ReadFromJsonAsync<ErrorResponse>(cancellationToken);
                this._logger.LogError($"{nameof(AddCustomPinAsync)} - Status:{errorResponse?.Status} Details:{errorResponse?.Error}");

                return new XlockResponse<PinInfo[]>
                {
                    Status = XlockResponseStatus.PermanentError,
                    StatusMessage = "Unauthorized",
                };
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                var errorResponse = await response.Content.ReadFromJsonAsync<ErrorResponse>(cancellationToken);
                this._logger.LogError($"{nameof(AddCustomPinAsync)} - Status:{errorResponse?.Status} Details:{errorResponse?.Error}");

                return new XlockResponse<PinInfo[]>
                {
                    Status = XlockResponseStatus.TemporaryError,
                    StatusMessage = $"{errorResponse?.Error}",
                };
            }

            if (response.IsSuccessStatusCode)
            {
                var pagingResponse = await response.Content.ReadFromJsonAsync<PagingResponse<PinInfo>>(cancellationToken);
                if (pagingResponse is null)
                {
                    return new XlockResponse<PinInfo[]>
                    {
                        Status = XlockResponseStatus.TemporaryError,
                        StatusMessage = "No pagigng response",
                    };
                }

                if (pagingResponse.Status == 0) //0 = OK
                {
                    var pinInfos = pagingResponse.Data?.SelectMany(o => o.Values).ToArray();

                    return new XlockResponse<PinInfo[]>
                    {
                        Status = XlockResponseStatus.Success,
                        Data = pinInfos,
                    };
                }
            }

            var textResponse = await response.Content.ReadAsStringAsync();

            this._logger.LogError($"{nameof(AddCustomPinAsync)} - {response.StatusCode} {textResponse}");

            return new XlockResponse<PinInfo[]>
            {
                Status = XlockResponseStatus.TemporaryError,
                StatusMessage = $"Unknown failure {textResponse}",
            };
        }

        /// <summary>
        /// Get the logs of the given lock
        /// </summary>
        /// <param name="lockId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<XlockResponse<LockRecord[]>> GetLockLogsAsync(
            string lockId,
            DateTime? startTime = null,
            DateTime? endTime = null,
            CancellationToken cancellationToken = default)
        {
            var parameters = new Dictionary<string, string>()
            {
                { "lockId", lockId },
            };

            if (startTime.HasValue)
            {
                var timestamp = new DateTimeOffset(startTime.Value).ToUnixTimeMilliseconds();
                parameters.Add("startTime", $"{timestamp}");
            }

            if (endTime.HasValue)
            {
                var timestamp = new DateTimeOffset(endTime.Value).ToUnixTimeMilliseconds();
                parameters.Add("endTime", $"{timestamp}");
            }

            string query;
            using (var content = new FormUrlEncodedContent(parameters))
            {
                query = await content.ReadAsStringAsync(cancellationToken);
            }

            using var response = await this._httpClient.GetAsync($"/v1-getLockLogs?{query}", cancellationToken);

            if (response.StatusCode == HttpStatusCode.RequestTimeout)
            {
                return new XlockResponse<LockRecord[]>
                {
                    Status = XlockResponseStatus.Timeout
                };
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                var errorResponse = await response.Content.ReadFromJsonAsync<ErrorResponse>(cancellationToken);
                this._logger.LogError($"{nameof(GetLockLogsAsync)} - Status:{errorResponse?.Status} Details:{errorResponse?.Error}");
                
                return new XlockResponse<LockRecord[]>
                {
                    Status = XlockResponseStatus.TemporaryError,
                    StatusMessage = $"{errorResponse?.Error}",
                };
            }

            if (response.IsSuccessStatusCode)
            {
                //var pagingResponse1 = await response.Content.ReadAsStringAsync(cancellationToken);

                var pagingResponse = await response.Content.ReadFromJsonAsync<PagingResponse<LockRecord>>(cancellationToken);
                if (pagingResponse is null)
                {
                    return new XlockResponse<LockRecord[]>
                    {
                        Status = XlockResponseStatus.TemporaryError,
                        StatusMessage = "No pagigng response",
                    };
                }

                if (pagingResponse.Status == 0) //0 = OK
                {
                    var lockRecords = pagingResponse.Data?.SelectMany(o => o.Values).ToArray();

                    return new XlockResponse<LockRecord[]>
                    {
                        Status = XlockResponseStatus.Success,
                        Data = lockRecords,
                    };
                }
            }

            this._logger.LogError($"{nameof(GetLockLogsAsync)} - {response.StatusCode}");

            return new XlockResponse<LockRecord[]>
            {
                Status = XlockResponseStatus.TemporaryError,
                StatusMessage = "Unknown failure",
            };
        }
    }
}
