# CtrlFin

Aplicação de finanças pessoais em Angular 21, com componentes PrimeNG e interface em português.

## Funcionalidades

- Planejamento do mês atual e projeção dos próximos 1 a 24 meses.
- Cadastro e edição de ganhos, ganhos recorrentes, gastos, gastos recorrentes e grupos.
- Configuração dos saldos de poupança e FGTS e das regras de projeção.
- Tabelas com busca, formulários em diálogo e confirmação de exclusão.
- Cadastro e login com sessão protegida por cookie; ao criar a primeira conta, os dados financeiros existentes são associados a ela.

## Desenvolvimento local

Inicie a API em um terminal, usando o perfil HTTPS:

```powershell
dotnet run --project ..\PersonalFinance-API\PersonalFinance-API\PersonalFinance-API.csproj --launch-profile https
```

Em outro terminal, inicie a interface:

```powershell
npm start
```

A interface fica disponível em `http://localhost:4200`. O proxy local encaminha `/api` para `https://localhost:7032`.

O endereço base da API é configurado em `src/environments/environment.development.ts` (desenvolvimento) e `src/environments/environment.ts` (build de produção). Por padrão, ambos usam `/api`, recomendado com um proxy/reverse proxy de mesma origem para que o cookie HttpOnly seja enviado pelo navegador sem configuração adicional de CORS. O destino do proxy de desenvolvimento pode ser alterado em `proxy.conf.json`.

As senhas são armazenadas com hash do ASP.NET Identity. O cookie de autenticação não é acessível por JavaScript; “Mantenha-me conectado” habilita um cookie persistente de sete dias. Sem essa opção, a sessão usa um cookie de navegador e expira após 12 horas.

## Verificação

```powershell
npm run build
npm test -- --watch=false
```
