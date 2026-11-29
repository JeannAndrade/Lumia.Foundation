# ADR 0002: `Lumia.Foundation.AspNetCore` como pacote de código compartilhado entre `.Api` e `.Web`

- Status: Proposta (2026-11-29); passa a Aceita quando a spec 0007 do Flashcard for implementada
- Substitui em parte o [ADR 0001](0001-divisao-do-aspnetcore-em-api-e-web.md): itens **2** ("sem pacote base") e **6** ("`AspNetCore` descontinuado")

## Contexto

O ADR 0001 dividiu o pacote em `.Api` e `.Web` e decidiu que **não haveria pacote base**, porque o único trecho compartilhado era um método de um só lado. Ele deixou uma porta aberta: "se um Web precisar da convenção por assembly, extrai-se uma base nesse momento".

Esse momento chegou com os **health checks**. A Presentation do Flashcard (um host Web) precisa expor `/health/live` e `/health/ready`, e o contrato existe só no `.Api`:

- `LumiaHealthCheckPaths`, `LumiaHealthCheckTags` e `MapLumiaHealthChecks` (anônimo, texto puro, 503 quando `Unhealthy`);
- referenciar o `.Api` no Web arrastaria controllers, filtros, OpenAPI e Scalar, e acoplaria dois pacotes que o ADR 0001 separou de propósito;
- copiar o código para o `.Web` criaria duas fontes do mesmo contrato, com risco de divergência e ambiguidade (mesmos nomes em namespaces diferentes).

O pacote `Lumia.Foundation.AspNetCore` existe (0.31.0), está vazio (só `LegacyPackageMarker`) e ninguém o referencia em produção.

## Decisão

1. O `Lumia.Foundation.AspNetCore` **deixa de ser legado** e passa a ser o **pacote de código ASP.NET Core compartilhado entre `.Api` e `.Web`**, a partir da 0.33.0. Só tem `FrameworkReference` a `Microsoft.AspNetCore.App`, sem `PackageReference`.
2. **Regra do pacote:** só entra nele código usado por **ambos** `.Api` e `.Web`. Código de um só lado fica no pacote dele.
3. Conteúdo inicial: os health checks (`LumiaFoundation.AspNetCore.HealthChecks` para as constantes; `LumiaFoundation.AspNetCore.Commons.Extensions` para `MapLumiaHealthChecks`).
4. **Fonte única:** o `.Api` **remove** os três tipos de saúde e o `.Api` e o `.Web` passam a **depender** do `AspNetCore`. Sem cópia, sem tipo de repasse, sem `TypeForwardedTo`.
5. `LegacyPackageMarker` é removido. As versões novas não são marcadas como obsoletas; a 0.31.0 continua marcada.
6. Versões: `AspNetCore`, `.Api` e `.Web` em 0.33.0. Para o `.Api` é **mudança incompatível** (namespaces dos tipos de saúde), aceitável em 0.x e comunicada na nota de versão e no README.

## Alternativas consideradas

- **Copiar o contrato para o `.Web`** (namespace próprio, `.Api` intocado): sem impacto nos consumidores, mas duas fontes do mesmo contrato, teste de paridade permanente e nomes duplicados em namespaces diferentes. Descartada.
- **`.Web` referenciar o `.Api`:** traz dependências que o Web não usa e desfaz a separação do ADR 0001. Descartada.
- **Pacote novo `AspNetCore.Common`:** igual ao reaproveitamento do `AspNetCore`, mas com um nome a mais para publicar e um pacote legado vazio sobrando. Descartada.
- **Mover para o `Core`:** o `Core` não referencia o framework ASP.NET e ganharia essa dependência sem necessidade. Descartada.

## Consequências

- **Mudança incompatível no `.Api`** com impacto nos hosts que usam saúde: Flashcard `Service` e Vault `Service` precisam trocar `using` e subir para o `.Api` 0.33.0 (tabela de migração no README do `.Api`).
- Todo host `.Api` ou `.Web` passa a restaurar mais um pacote pequeno, sem uso além dos tipos compartilhados.
- `AspNetCore` e `AspNetCore.Test` entram no `LumiaFoundation.slnx`, e o workflow de publicação passa a testá-los e empacotá-los.
- O teste de arquitetura dos consumidores continua válido (a regra "Api proíbe `.Web` e Web proíbe `.Api`" não é afetada; ambos podem depender do `AspNetCore`).
- Quem ficar na 0.32.x continua funcionando; os pacotes antigos seguem publicados.
- Um terceiro tipo de código compartilhado exigirá só atender à regra do pacote; qualquer mudança de comportamento no contrato de saúde (por exemplo, detalhes na resposta) exige ADR, porque a Presentation é publicada.

## Como validar

1. `dotnet build` e `dotnet test` da solution, com `AspNetCore` e `AspNetCore.Test` incluídos, verdes.
2. `dotnet pack`: `.Api` e `.Web` listam `Lumia.Foundation.AspNetCore` 0.33.0; o `AspNetCore` não lista pacote nenhum.
3. Host mínimo que referencia só o `.Api` (e outro só o `.Web`): `/health/live` responde 200 `Healthy`; `/health/ready` responde 503 `Unhealthy` com uma verificação com tag que falha.
