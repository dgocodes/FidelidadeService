using System;
using System.Net.Http;
using System.Net.Http.Headers;

namespace FidelidadeService.CrossCutting.Api
{
    public abstract class BaseApi
    {
        protected readonly HttpClient client;

        public BaseApi(string urlBase)
        {
            client = new HttpClient()
            {
                BaseAddress = new Uri(urlBase)
            };

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));
        }
    }
}
