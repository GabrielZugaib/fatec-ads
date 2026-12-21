const app = require("./app/config/server");
require("./app/routes/paginas")(app);

if (require.main === module) {
    const porta = process.env.PORT || 3000;
    app.listen(porta, () => console.log(`Servidor em http://localhost:${porta}`));
}
module.exports = app;
