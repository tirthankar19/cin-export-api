using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using cin_export_api.Model;
using Microsoft.Extensions.Options;
using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;

namespace cin_export_api.Services
{
    public class S3PresignedUrlService : IS3PresignedUrlService
    {
        private readonly AwsSettings _awsSettings;
        private readonly AmazonS3Client _s3Client;

        public S3PresignedUrlService(IOptions<AwsSettings> awsOptions)
        {
            _awsSettings = awsOptions.Value;

            AWSCredentials credentials;
            if (!string.IsNullOrEmpty(_awsSettings.SessionToken))
            {
                credentials = new SessionAWSCredentials(_awsSettings.AccessKey, _awsSettings.SecretKey, _awsSettings.SessionToken);
            }
            else
            {
                credentials = new BasicAWSCredentials(_awsSettings.AccessKey, _awsSettings.SecretKey);
            }

            _s3Client = new AmazonS3Client(credentials, RegionEndpoint.GetBySystemName(_awsSettings.Region));
        }

        public async Task<List<(string Key, string Url)>> GeneratePresignedUrlsAsync(int maxCount)
        {
            var result = new List<(string Key, string Url)>(maxCount);
            var tasks = new List<Task<(string, string)>>();

            for (int i = 0; i < maxCount; i++)
            {
                tasks.Add(Task.Run(() =>
                {
                    var key = Guid.NewGuid().ToString();
                    var request = new GetPreSignedUrlRequest
                    {
                        BucketName = _awsSettings.BucketName,
                        Key = key,
                        Verb = HttpVerb.PUT,
                        Expires = DateTime.UtcNow.AddMinutes(15),
                        ContentType = _awsSettings.ContentType
                    };
                    var url = _s3Client.GetPreSignedURL(request);
                    return (key, url);
                }));
            }

            var urls = await Task.WhenAll(tasks);
            result.AddRange(urls);
            return result;
        }
    }
}