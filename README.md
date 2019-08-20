# PontoFidelidade
Sistema de pontos de fidelidade

# Passos para executar o código

1 - Verificar a string de conexão no appsettings.json do projeto web, por padrão vem setado uma instancia local, caso queria trocar basta passar um novo valor para a chave ConnectionFidelidadeService.

2 - Com o projeto FidelidadeService.Data setado no package manage console, executar o seguinte o comando update-database, lembrando que o projeto web tem que está como projeto principal de build (Set as startup project)

3 - Após a execução do comando acima a aplicação está pronta pra ser executada.

A aplicação foi desenvolvida no visual studio 2019, utilizando.net core 2.2 e EF Core,  fluent validation foi utilizado para implemtar validações de dominio.

*Referente a estrutura, foi feita da maneira mais simples possivel, pois não se trata de um dominio complexo, sendo assim vi senti a necessidade de implentar o design unitofwork para gerenciar as transações de BD tão pouco CQRS que aplicaria uma complexidade maior ao código.*


