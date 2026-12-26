Registo de actividades

Projeto: SysHotel

Tipo de projeto: Sistema de Gestão Hoteleiro
Tecnologia:C# Windows Forms e SQL Server
Repositório:GitHub-SysHotel 

1. Planeamento do projeto

. Definição do tema:Sistema de Gestão Hoteleira.
. Escolha do nome:SysHotel.
. Criação do repositóroi no GitHub.

2. Modelagem da base de dados

. identificação da 7 entidades:HOSPEDE,QUARTO,TIPOQUARTO,RESERVA,RESERVAQUARTO,ESTADIA E PAGAMENTO.
. Definição dos campos de cada entidade
. Identificação das chaves primárias(PK) e chaves estrangeiras(FK).
. Definição dos relacionamentos e cardinalidade.
. Revisão inicial do modelo de dados.

3.Resultado Alcançado

Foi elaboradoo primeiro Diagrama Entidade-Relacionamento(DER),contendo 7 entidades e os respectivos relacionammentos.

4.Próximas actividades
. Revisão técnica do modelo de dados.
. Definição dos tipos de dados.
. Criação do ficheiro schema.sql.
. Implementação da base de dados no SQL Server.
. Registo das alterações atráves do Git  Github.

## 20/12/2026 - Teste de ligação à base de dados
Atividades realizadas:
1. Implementação da classe de coneção à base de dados.
2. Configuração da ligação ao SQL Server.
3. Implementação do teste de coneção na aplicação.
4. Correçao da cadeia de ligação.
5. Compilação da solução sem erros.
6. Teste da ligação entre a aplicação e a base de dados SysHotel.

Resultado otido: 
Ligação á base de dados estabelecida com sucesso.


##25-26/12/2026- Desenvolvimento da Gestão de Utilizadores e Autenticação

### Atividades realizadas

- Implementação da gestão de utilizadores.
- Criação dos perfis Administrador, Rececionista e Financeiro.
- Organização das permissões de acesso por perfil.
- Implementação das camadas DAL, Modelo e BLL.
- Ligação da aplicação à base de dados SQL Server.
- Implementação do registo de utilizadores.
- Validação dos campos obrigatórios.
- Proteção das palavras-passe através de hash com PBKDF2.
- Criação do formulário de Login.
- Implementação da autenticação de utilizadores.
- Implementação da opção para mostrar e ocultar a palavra-passe.
- Configuração do Login como formulário inicial da aplicação.
- Criação do botão Sair com confirmação antes de fechar o sistema.

### Testes realizados

- Testado o registo de utilizadores com sucesso.
- Testada a limpeza dos campos do formulário.
- Testada a visualização e ocultação da palavra-passe.
- Testada a autenticação com credenciais válidas.
- Confirmada a mensagem de acesso autorizado.
- Testado o botão Sair, incluindo as opções Sim e Não.

### Estado atual do projeto

Concluída a primeira versão funcional da gestão de utilizadores e do Login.

### Próximas atividades

- Desenvolver o formulário principal do SysHotel.
- Implementar a navegação após a autenticação.
- Aplicar as permissões conforme o perfil do utilizador.
- Continuar o desenvolvimento dos módulos de gestão hoteleira.
- Realizar testes e melhorar a interface.







