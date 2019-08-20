using FidelidadeService.CrossCutting.Api.LinxApiService.Entities.Queries;
using FidelidadeService.CrossCutting.Api.LinxApiService.Entities.Results;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace FidelidadeService.CrossCutting.Api.LinxApiService
{
    public class FidelidadeServiceApi : BaseApi
    {
        public FidelidadeServiceApi()
            : base("https://hfllinxintegracaogiftwebapi-hom.azurewebsites.net/swagger/ui/index")
        {

        }

        public ResultConsultaPontos ConsultaPontos(ParamConsultaFidelizacao parametros)
        {
            var requisicao = new HttpRequestMessage(HttpMethod.Post, "/LinxServiceApi/FidelidadeService/ConsultaFidelizacao");

            var filtros = JsonConvert.SerializeObject(parametros).Replace('\'', '\"');

            requisicao.Content = new StringContent(filtros, Encoding.UTF8, "application/json");

            var resp = client.SendAsync(requisicao).Result;

            return JsonConvert.DeserializeObject<ResultConsultaPontos>(resp.Content.ReadAsStringAsync().Result); 
        }
    }
}
