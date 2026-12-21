// Servidor HTTP mínimo, sem Express: a mesma resposta para qualquer endereço.
const http = require("http");

const server = http.createServer((req, res) => {
    // Sem o charset o navegador adivinha a codificação e o acento pode sair quebrado.
    res.writeHead(200, { "Content-Type": "text/html; charset=utf-8" });
    res.end("<h1>Site da Fatec Sorocaba</h1>");
});

if (require.main === module) server.listen(3000, () => console.log("Servidor em http://localhost:3000"));
module.exports = server;
