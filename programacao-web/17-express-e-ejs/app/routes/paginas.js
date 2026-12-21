// Endereço, view e título de cada página. Página nova = uma linha aqui e um .ejs.
const PAGINAS = [
    ["/", "home/index", "Início"],
    ["/informacao/historia", "informacao/historia", "História"],
    ["/informacao/cursos", "informacao/cursos", "Cursos"],
    ["/informacao/professores", "informacao/professores", "Professores"],
    ["/admin/formulario_adicionar_usuario", "admin/adicionar_usuario", "Adicionar usuário"],
];

module.exports = function (app) {
    for (const [endereco, view, titulo] of PAGINAS) {
        app.get(endereco, (req, res) => res.render(view, { titulo, paginas: PAGINAS }));
    }
    app.use((req, res) => res.status(404).render("erro", { titulo: "Página não encontrada", paginas: PAGINAS }));
};
