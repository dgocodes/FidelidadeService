using Newtonsoft.Json;
using System;

namespace FidelidadeService.CrossCutting.Api.LinxApiService.Entities.Results
{
    [Serializable]
    public class ResultConsultaPontos
    {
        [JsonProperty(PropertyName = "nsuCliente")]
        public string NsuCliente { get; set; }

        [JsonProperty(PropertyName = "resultado")]
        public string Resultado { get; set; }

        [JsonProperty(PropertyName = "saldoPontos")]
        public int SaldoPontos { get; set; }

        [JsonProperty(PropertyName = "saldoEmReais")]
        public decimal? SaldoReais { get; set; }

        [JsonProperty(PropertyName = "mensagemErro")]
        public string MensagemErro { get; set; }
    }
}
