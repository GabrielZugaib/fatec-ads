const janela = document.getElementById("janela");
const titulo = document.getElementById("titulo");
let quebrada = false;

function mostrar(estado) {
    janela.src = `janela-${estado}.svg`;
    janela.alt = titulo.innerText = `Janela ${estado}`;
}

janela.addEventListener("mouseover", () => { if (!quebrada) mostrar("aberta"); });
janela.addEventListener("mouseout", () => { if (!quebrada) mostrar("fechada"); });
janela.addEventListener("click", () => {
    if (quebrada) return; // o aviso repetia a cada clique
    quebrada = true;
    mostrar("quebrada");
    alert("Você quebrou a janela! Ela nunca mais será a mesma! :(");
});
