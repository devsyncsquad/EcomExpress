using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;

namespace WorkerServiceAWS
{
    public static class AWSSigner
    {
        public static HttpRequestMessage SignRequest(
            string accessToken,
            string awsAccessKey,
            string awsSecretKey,
            string awsRoleArn,
            string baseUrl,
            string requestPathAndQuery,
            string httpMethod = "GET",
            string region = "us-east-1", // Region for SP-API
            string service = "execute-api")
        {
            var url = baseUrl + requestPathAndQuery;
            var uri = new Uri(url);

            var now = DateTime.UtcNow;
            var amzDate = now.ToString("yyyyMMddTHHmmssZ");
            var dateStamp = now.ToString("yyyyMMdd");

            var request = new HttpRequestMessage(new HttpMethod(httpMethod), uri);

            // Add required headers
            request.Headers.Host = uri.Host;
            request.Headers.Add("x-amz-date", amzDate);
            request.Headers.Add("x-amz-access-token", accessToken);

            string canonicalUri = uri.AbsolutePath;
            string canonicalQueryString = uri.Query.TrimStart('?');
            string canonicalHeaders = $"host:{uri.Host}\n" + $"x-amz-access-token:{accessToken}\n" + $"x-amz-date:{amzDate}\n";
            string signedHeaders = "host;x-amz-access-token;x-amz-date";
            string payloadHash = Hash(""); // GET request has empty body

            string canonicalRequest = $"{httpMethod}\n{canonicalUri}\n{canonicalQueryString}\n{canonicalHeaders}\n{signedHeaders}\n{payloadHash}";

            string algorithm = "AWS4-HMAC-SHA256";
            string credentialScope = $"{dateStamp}/{region}/{service}/aws4_request";
            string stringToSign = $"{algorithm}\n{amzDate}\n{credentialScope}\n{Hash(canonicalRequest)}";

            byte[] signingKey = GetSignatureKey(awsSecretKey, dateStamp, region, service);
            string signature = ToHexString(HmacSHA256(signingKey, stringToSign));

            string authorizationHeader = $"{algorithm} Credential={awsAccessKey}/{credentialScope}, SignedHeaders={signedHeaders}, Signature={signature}";

            request.Headers.TryAddWithoutValidation("Authorization", authorizationHeader);

            return request;
        }

        private static byte[] HmacSHA256(byte[] key, string data)
        {
            var hmac = new HMACSHA256(key);
            return hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        }

        private static byte[] GetSignatureKey(string secretKey, string dateStamp, string regionName, string serviceName)
        {
            byte[] kDate = HmacSHA256(Encoding.UTF8.GetBytes("AWS4" + secretKey), dateStamp);
            byte[] kRegion = HmacSHA256(kDate, regionName);
            byte[] kService = HmacSHA256(kRegion, serviceName);
            byte[] kSigning = HmacSHA256(kService, "aws4_request");
            return kSigning;
        }

        private static string Hash(string data)
        {
            using var sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(data));
            return ToHexString(bytes);
        }

        private static string ToHexString(byte[] bytes)
        {
            var builder = new StringBuilder();
            foreach (byte b in bytes)
                builder.Append(b.ToString("x2"));
            return builder.ToString();
        }
    }
}