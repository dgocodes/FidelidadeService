using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace FidelidadeService.CrossCutting.Api.LinxApiService.Entities.Queries
{
    [Serializable]
    public class ParamConsultaFidelizacao
    {
        [JsonProperty(PropertyName = "chaveIntegracao")]
        public string Chave { get; set; }

        [JsonProperty(PropertyName = "codigoLoja")]
        public string CodigoLoja { get; set; }

        [JsonProperty(PropertyName = "numeroCartao")]
        public string NumeroCartao { get; set; }

        [JsonProperty(PropertyName = "nsuCliente")]
        public Guid NsuCliente { get; set; }

        [JsonProperty(PropertyName = "codigoSeguranca")]
        public string CodigoSeguranca { get; set; }

        public ParamConsultaFidelizacao(string chave, string codigoLoja, string numeroCartao)
        {
            NsuCliente = Guid.NewGuid();
            Chave = chave;
            CodigoLoja = codigoLoja;
            NumeroCartao = numeroCartao;
        }


        //        {
        //  "chaveIntegracao": "4B335B6F-9C4D-47F7-B798-C46FFBC4881A",
        //  "codigoLoja": "1",
        //  "numeroCartao": "32231126850",
        //  "nsuCliente": "ed3321a0-a040-4193-b309-a295f932e9ed",
        //  "codigoSeguranca": ""
        //}


    }
}
