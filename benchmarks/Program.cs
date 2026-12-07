using System;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Didit;

using var http = new HttpClient(new FixtureHandler());
using var client = new DiditClient(new DiditClientOptions
{
    HttpClient = http,
    ApiKey = "benchmark-fixture",
    OrganizationId = "org-test",
    ApplicationId = "app-test",
});
var request = new SessionsCreateParams { WorkflowId = "wf" };
Measure("HTTP, reused client", () => client.MonitoringEvents.DeleteAsync("event").GetAwaiter().GetResult());
Measure("HTTP with JSON request and response", () => client.Sessions.CreateAsync(request).GetAwaiter().GetResult());

const string secret = "whsec_test_benchmark";
var seconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
var body = Encoding.UTF8.GetBytes("{\"timestamp\":" + seconds + ",\"extra\":\"" + new string('x', 4096) + "\"}");
var signature = Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), body)).ToLowerInvariant();
Func<string, string?> headers = name => name == "X-Signature" ? signature : null;
Measure("Webhook, 4 KiB raw body", () => DiditWebhooks.Verify(body, headers, secret));

static void Measure(string name, Action operation)
{
    const int iterations = 5000;
    for (var i = 0; i < 500; i++)
    {
        operation();
    }

    var latency = new double[5];
    var allocations = new long[5];
    for (var sample = 0; sample < latency.Length; sample++)
    {
        var start = Stopwatch.GetTimestamp();
        var bytes = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < iterations; i++)
        {
            operation();
        }

        allocations[sample] = (GC.GetAllocatedBytesForCurrentThread() - bytes) / iterations;
        latency[sample] = Stopwatch.GetElapsedTime(start).TotalNanoseconds / iterations;
    }

    Array.Sort(latency);
    Array.Sort(allocations);
    Console.WriteLine(FormattableString.Invariant($"{name}: {latency[2]:F0} ns/op, {allocations[2]} B/op"));
}

internal sealed class FixtureHandler : HttpMessageHandler
{
    private static readonly byte[] Response = "{\"session_id\":\"fixture\",\"url\":true}"u8.ToArray();

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = request.Method == HttpMethod.Delete
            ? new HttpResponseMessage(HttpStatusCode.NoContent)
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(Response) };
        return Task.FromResult(response);
    }
}
