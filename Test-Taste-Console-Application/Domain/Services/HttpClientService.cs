using System;
using System.Net.Http;
using System.Net.Http.Headers;
using Test_Taste_Console_Application.Constants;

namespace Test_Taste_Console_Application.Domain.Services
{
    ///<summary>
    /// A service to create the HttpClient. 
    ///</summary>
    public class HttpClientService
    {
        public HttpClient Client { get; }

        public HttpClientService()
        {
            Client = new HttpClient
            {
                BaseAddress = new Uri(Test_Taste_Console_Application.Constants.UriPath.BaseUri)
            };

            // Add API key here
            Client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", "4f8da689-1aef-447d-9034-d6b3ce00bf0f");
        }
    }
}
