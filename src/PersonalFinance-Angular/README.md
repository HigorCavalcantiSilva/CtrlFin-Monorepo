# CtrlFin

Aplicação de finanças pessoais em Angular 21, com componentes PrimeNG e interface em português.

## Funcionalidades

- Planejamento do mês atual e projeção dos próximos 1 a 24 meses.
- Cadastro e edição de ganhos, ganhos recorrentes, gastos, gastos recorrentes e grupos.
- Configuração dos saldos de poupança e FGTS e das regras de projeção.
- Tabelas com busca, formulários em diálogo e confirmação de exclusão.
- Cadastro e login com sessão protegida por cookie; ao criar a primeira conta, os dados financeiros existentes são associados a ela.

## Organização da interface financeira

`finance-page` coordena a rota e as operações da API; os componentes filhos isolam as responsabilidades visuais e os formulários:

- `finance-planning-dashboard`: resumo, gráfico e painéis mensais.
- `finance-record-list` e `finance-record-details`: listagem e visualização de registros.
- `finance-entry-dialog` e `finance-settings-panel`: formulários de lançamento e configurações.
- `finance-record.utils.ts`: regras compartilhadas de status, recorrência e parcelamento.
- `shared/field-error`: mensagens reutilizáveis de validação.

## Desenvolvimento local

Inicie a API em um terminal, usando o perfil HTTPS:

```powershell
dotnet run --project ..\PersonalFinance-API\PersonalFinance-API\PersonalFinance-API.csproj --launch-profile https
```

Em outro terminal, inicie a interface:

```powershell
npm start
```

A interface fica disponível em `http://localhost:4200`. No desenvolvimento, o proxy encaminha `/api` para `https://localhost:7032` e remove o prefixo antes de enviar a chamada à API.

O endereço base da API é configurado em `src/environments/environment.development.ts` (desenvolvimento) e `src/environments/environment.ts` (build de produção). O desenvolvimento usa `/api` por causa do proxy; em produção, o valor padrão é vazio porque a API publica as rotas na raiz do mesmo domínio. O destino do proxy local pode ser alterado em `proxy.conf.json`.

As senhas são armazenadas com hash do ASP.NET Identity. O cookie de autenticação não é acessível por JavaScript; “Mantenha-me conectado” habilita um cookie persistente de sete dias. Sem essa opção, a sessão usa um cookie de navegador e expira após 12 horas.

## Verificação

```powershell
npm run build
npm test -- --watch=false
```
