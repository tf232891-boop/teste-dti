Um sistema simples de gerenciamento de Leads, com API em **.NET 6** e frontend em **React**.  
---
## Como rodar o projeto

Backend (.NET API)
1. Entre na pasta do projeto backend:
   cd LeadManager
   cd LeadManager.API
Restaure os pacotes:

dotnet restore
Execute a aplicação:

dotnet run
A API rodará em:
https://localhost:7224

Acesse o Swagger em:
https://localhost:7224/swagger

Frontend (React)
Entre na pasta do projeto React:

cd leadmanager-frontend
Instale as dependências:

npm install
npm install axios
Execute o app:

npm start
O frontend abrirá em:

http://localhost:3000

Caso o back-end esteja em outra porta: vá em leadmanager-frontend/src/App.js e mudar baseURL para a devida porta.
