# 🔍 Diagnóstico de Problemas de Conexão com o Banco de Dados

## 🚨 **Erro Atual:**
```
Login failed for user 'netdesafio_admin'
Cannot open database "NetDesafioDB" requested by the login
```

## 🔧 **Possíveis Soluções:**

### **1. Verificar Credenciais no Azure Portal**
- Acesse o [Azure Portal](https://portal.azure.com)
- Vá para o servidor SQL: `netdesafio-server.database.windows.net`
- Verifique se o usuário `netdesafio_admin` existe
- Confirme se a senha está correta
- Verifique se o banco `NetDesafioDB` existe

### **2. Testar Conexão Simples**
Execute a aplicação e teste apenas a conexão:
```bash
dotnet run
```

Depois acesse: `http://localhost:5180/test-connection`

### **3. Verificar Firewall do Azure**
- No Azure Portal, vá para o servidor SQL
- Em "Networking" ou "Firewall"
- Adicione seu IP atual às regras de firewall
- Ou habilite "Allow Azure services and resources to access this server"

### **4. String de Conexão Alternativa**
Se o problema persistir, tente esta string de conexão:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=netdesafio-server.database.windows.net;Database=NetDesafioDB;User Id=netdesafio_admin;Password=Gabrielp08!;Encrypt=true;TrustServerCertificate=true;Connection Timeout=60;"
  }
}
```

### **5. Criar Banco de Dados (se não existir)**
Se o banco não existir, você pode:
1. Criar via Azure Portal
2. Ou usar uma string de conexão que conecte ao servidor master primeiro

### **6. Verificar Status do Servidor**
- No Azure Portal, verifique se o servidor está "Online"
- Verifique se não há manutenção programada

## 🧪 **Testes de Diagnóstico:**

### **Teste 1: Conexão Básica**
```bash
curl http://localhost:5180/test-connection
```

### **Teste 2: Weather Forecast (sem banco)**
```bash
curl http://localhost:5180/weatherforecast
```

### **Teste 3: Verificar Logs**
Execute `dotnet run` e observe os logs para mais detalhes do erro.

## 📋 **Checklist de Verificação:**

- [ ] Servidor SQL está online no Azure
- [ ] Usuário `netdesafio_admin` existe
- [ ] Senha está correta
- [ ] Banco `NetDesafioDB` existe
- [ ] Firewall permite sua conexão
- [ ] String de conexão está correta
- [ ] Aplicação está rodando na porta correta

## 🆘 **Se Nada Funcionar:**

1. **Criar novo usuário** no Azure Portal
2. **Resetar senha** do usuário existente
3. **Criar novo banco** de dados
4. **Verificar permissões** do usuário no banco
5. **Contatar suporte** do Azure se necessário

## 📞 **Próximos Passos:**

1. Execute `dotnet run`
2. Teste `http://localhost:5180/test-connection`
3. Se falhar, verifique as credenciais no Azure Portal
4. Se funcionar, teste `http://localhost:5180/create-table`
