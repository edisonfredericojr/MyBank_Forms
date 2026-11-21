# Continuidade do projeto MyBank

Estado curto do projeto. O diário e as referências dos chats ficam em `log.md`.

## Objetivo

Projeto de estudo em VB.NET Windows Forms (.NET Framework 4.7.2, x86), com cadastro bancário, depósito, saque, extrato e impressão. Solution oficial: `MyBank\CadContaBancaria.sln`.

## Estado atual e ponto de retomada

- 21/11/2026 [observado]: branch ativa `saque-deposito-refatoracao` em `9073231`, igual à referência local `origin/saque-deposito-refatoracao`. O marco anterior está em `saque-deposito` (`11b717e`), igual à referência local `origin/implementar-saque-deposito`. Ambos partem de `bcf5c65`. A refatoração está no commit; a descrição de setembro sobre o stash é histórica. Nenhuma alteração de código em `MyBank/` estava pendente.
- Fluxo oficial: Form → interface BLL → implementação BLL → ICrudGenerico/CrudGenerico → MySQL. Os modais recebem a conta selecionada e `IBLLMovimentacao`. O extrato usa movimentos persistidos por conta. O cadastro não edita saldo. O legado comentado fica disponível como material de estudo.
- Falhas esperadas marcadas com `Movimentacao.FalhaEsperada` viram aviso nos formulários; falhas técnicas seguem `GravarErro` e `EMensagemErro`. A BLL de movimentação não mostra mensagens de interface.
- Verificação: Debug/Release x86 (0 erros, 0 avisos) e 35 verificações de CRUD simulado [documentado, setembro]. Testes manuais [relatado pelo usuário em 17/11], sem cenários/resultados registrados. Aprovação funcional e homologação com MySQL de teste não confirmadas na documentação consultada. Esta sessão conferiu fontes e Git.

## Pendências (quando solicitado)

1. Registrar os cenários já testados manualmente e homologar os que faltarem: isolamento entre contas, persistência, saldo intacto após edição, falha parcial, exclusão e impressão.
2. Avaliar atomicidade e concorrência entre saldo e lançamento; avaliar também as gravações cadastrais separadas, exclusão por cliente e geração de IDs por `MAX + 1`.
3. Decidir se cópias antigas e ZIPs versionados em `9073231` devem sair da árvore corrente.
4. Definir uma base de conhecimento para .NET/VB. Até lá, o aprendizado fica referenciado no diário do projeto.
