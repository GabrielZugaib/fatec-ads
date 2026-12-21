// Rotas na mão: é o trabalho que o Express faz no exercício 17.
const http = require("http");

const PAGINAS = {
    "/": "Site da Fatec Sorocaba",
    "/historia": "História da Fatec Sorocaba",
    "/cursos": "Cursos da Fatec Sorocaba",
    "/professores": "Professores da Fatec Sorocaba",
};

const server = http.createServer((req, res) => {
    const caminho = new URL(req.url, "http://localhost").pathname; // tira o ?a=1 do endereço
    const titulo = PAGINAS[caminho];
    res.writeHead(titulo ? 200 : 404, { "Content-Type": "text/html; charset=utf-8" });
    res.end(`<h1>${titulo ?? "Página não encontrada"}</h1>`);
});

if (require.main === module) server.listen(3000, () => console.log("Servidor em http://localhost:3000"));
module.exports = server;
