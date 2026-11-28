const formatadorPreco = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' })

// 199.9 → "R$ 199,90"
export function formatarPreco(valor) {
  return formatadorPreco.format(valor)
}

const formatadorDataHora = new Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeStyle: 'short' })

// A API manda a data em UTC; o navegador mostra no horário local: "28/11/2026, 21:30"
export function formatarDataHora(dataUtc) {
  const texto = String(dataUtc)
  const temFuso = texto.endsWith('Z') || /[+-]\d{2}:\d{2}$/.test(texto)
  return formatadorDataHora.format(new Date(temFuso ? texto : `${texto}Z`))
}
