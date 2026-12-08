// Pixel-art desenhada em código: fonte 5x7, sprites 10x10 e cores das plataformas.
// Tudo vira SVG na hora (sem imagens nem fontes externas), então funciona mesmo sem internet.

// ---------- Fonte 5x7 (cada linha tem 5 "pixels": 1 aceso, 0 apagado) ----------
const FONTE = {
  A: ['01110', '10001', '10001', '11111', '10001', '10001', '10001'],
  B: ['11110', '10001', '10001', '11110', '10001', '10001', '11110'],
  C: ['01110', '10001', '10000', '10000', '10000', '10001', '01110'],
  D: ['11110', '10001', '10001', '10001', '10001', '10001', '11110'],
  E: ['11111', '10000', '10000', '11110', '10000', '10000', '11111'],
  F: ['11111', '10000', '10000', '11110', '10000', '10000', '10000'],
  G: ['01110', '10001', '10000', '10111', '10001', '10001', '01111'],
  H: ['10001', '10001', '10001', '11111', '10001', '10001', '10001'],
  I: ['01110', '00100', '00100', '00100', '00100', '00100', '01110'],
  J: ['00111', '00010', '00010', '00010', '00010', '10010', '01100'],
  K: ['10001', '10010', '10100', '11000', '10100', '10010', '10001'],
  L: ['10000', '10000', '10000', '10000', '10000', '10000', '11111'],
  M: ['10001', '11011', '10101', '10101', '10001', '10001', '10001'],
  N: ['10001', '10001', '11001', '10101', '10011', '10001', '10001'],
  O: ['01110', '10001', '10001', '10001', '10001', '10001', '01110'],
  P: ['11110', '10001', '10001', '11110', '10000', '10000', '10000'],
  Q: ['01110', '10001', '10001', '10001', '10101', '10010', '01101'],
  R: ['11110', '10001', '10001', '11110', '10100', '10010', '10001'],
  S: ['01111', '10000', '10000', '01110', '00001', '00001', '11110'],
  T: ['11111', '00100', '00100', '00100', '00100', '00100', '00100'],
  U: ['10001', '10001', '10001', '10001', '10001', '10001', '01110'],
  V: ['10001', '10001', '10001', '10001', '10001', '01010', '00100'],
  W: ['10001', '10001', '10001', '10101', '10101', '10101', '01010'],
  X: ['10001', '10001', '01010', '00100', '01010', '10001', '10001'],
  Y: ['10001', '10001', '01010', '00100', '00100', '00100', '00100'],
  Z: ['11111', '00001', '00010', '00100', '01000', '10000', '11111'],
  0: ['01110', '10001', '10011', '10101', '11001', '10001', '01110'],
  1: ['00100', '01100', '00100', '00100', '00100', '00100', '01110'],
  2: ['01110', '10001', '00001', '00010', '00100', '01000', '11111'],
  3: ['11111', '00010', '00100', '00010', '00001', '10001', '01110'],
  4: ['00010', '00110', '01010', '10010', '11111', '00010', '00010'],
  5: ['11111', '10000', '11110', '00001', '00001', '10001', '01110'],
  6: ['00110', '01000', '10000', '11110', '10001', '10001', '01110'],
  7: ['11111', '00001', '00010', '00100', '01000', '01000', '01000'],
  8: ['01110', '10001', '10001', '01110', '10001', '10001', '01110'],
  9: ['01110', '10001', '10001', '01111', '00001', '00010', '01100'],
  '!': ['00100', '00100', '00100', '00100', '00100', '00000', '00100'],
  '?': ['01110', '10001', '00001', '00010', '00100', '00000', '00100'],
  '-': ['00000', '00000', '00000', '11111', '00000', '00000', '00000'],
  '.': ['00000', '00000', '00000', '00000', '00000', '01100', '01100'],
}

// Transforma um texto num caminho SVG de quadradinhos. Devolve { d, largura } (altura = 7).
export function caminhoDoTexto(texto) {
  const limpo = String(texto).normalize('NFD').replace(/[̀-ͯ]/g, '').toUpperCase()
  let x = 0
  let d = ''
  for (const letra of limpo) {
    if (letra === ' ') {
      x += 4
      continue
    }
    const glifo = FONTE[letra]
    if (!glifo) continue
    glifo.forEach((linha, y) => {
      ;[...linha].forEach((pixel, coluna) => {
        if (pixel === '1') d += `M${x + coluna} ${y}h1v1h-1z`
      })
    })
    x += 6 // 5 de largura + 1 de espaço
  }
  return { d, largura: Math.max(x - 1, 1) }
}

// ---------- Sprites 10x10 ('.' = transparente; cada letra é uma cor da PALETA_SPRITE) ----------
export const PALETA_SPRITE = {
  k: '#1b1726', // contorno
  w: '#fff7e0', // claro
  g: '#c9c6d6', // cinza
  y: '#ffd23f', // amarelo
  r: '#ff4d6d', // vermelho
  b: '#a0622d', // marrom
  m: '#e0218a', // magenta
  c: '#00c2d1', // ciano
  v: '#3fbf5f', // verde
}

export const SPRITES = {
  espada: ['........kk', '.......kgk', '......kgk.', '.....kgk..', '.k..kgk...', '..kkgk....', '..kyk.....', '.kyykk....', 'kyk..k....', 'kk........'],
  bau: ['..........', '..kkkkkk..', '.kbbbbbbk.', 'kbbbbbbbbk', 'kkkkyykkkk', 'kbbbyybbbk', 'kbbbkkbbbk', 'kbbbbbbbbk', 'kkkkkkkkkk', '..........'],
  bandeira: ['k.........', 'kwkwkwkw..', 'kkwkwkwk..', 'kwkwkwkw..', 'kkwkwkwk..', 'k.........', 'k.........', 'k.........', 'k.........', 'kk........'],
  bola: ['...kkkk...', '.kkwwwwkk.', '.kwwkkwwk.', 'kwwkkkkwwk', 'kwwwkkwwwk', 'kkwwwwwwkk', 'kwkwwwwkwk', '.kwkkkkwk.', '.kkwwwwkk.', '...kkkk...'],
  torre: ['kkk.kk.kkk', 'kgkkggkkgk', 'kggggggggk', '.kggggggk.', '.kggkkggk.', '.kggkkggk.', '.kggggggk.', 'kggggggggk', 'kggggggggk', 'kkkkkkkkkk'],
  luva: ['..kkkkk...', '.krrrrrk..', 'krrrrrrrk.', 'krwrrrrrk.', 'krrrrrrrk.', 'kkrrrrrrk.', 'krkrrrrk..', '.kwwwwwk..', '.kwwwwwk..', '.kkkkkkk..'],
  pecas: ['..........', '..mmmmmm..', '..mmmmmm..', '....mm....', '....mm....', '..........', 'cc....yyyy', 'cc....yyyy', 'cccc..yyyy', 'cccc..yyyy'],
  pocao: ['...kkk....', '...kbk....', '...kwk....', '..kwwwk...', '.kwmmmwk..', 'kmmmmmmmk.', 'kmmwmmmmk.', 'kmmmmmmmk.', '.kmmmmmk..', '..kkkkk...'],
  nave: ['....kk....', '...kwwk...', '...kcck...', '..kwwwwk..', '.kwwwwwwk.', 'kwwkwwkwwk', 'kwk.ww.kwk', 'kk..kk..kk', '....yy....', '...y..y...'],
  moeda: ['....kk....', '...kyyk...', '...kyyk...', '....kk....', '..........', 'kkkkkkkkkk', 'kbbkbbbkbk', 'kkkkkkkkkk', 'kbkbbbkbbk', 'kkkkkkkkkk'],
  controle: ['..........', '..........', '.kkkkkkkk.', 'kggggggggk', 'kgkgggrggk', 'kkkkgrgrgk', 'kgkgggrggk', 'kggggggggk', '.kkk..kkk.', '..........'],
  carrinho: ['k.........', 'kk........', '.kkkkkkkkk', '.kwwwwwwk.', '.kwwwwwwk.', '..kwwwwk..', '..kkkkkkk.', '..........', '..kk..kk..', '..kk..kk..'],
  check: ['.........k', '........kk', '.......kk.', 'k.....kk..', 'kk...kk...', '.kk.kk....', '..kkk.....', '...k......', '..........', '..........'],
  cartucho: ['.kkkkkkkk.', '.kgkgkgkk.', '.kggggggk.', '.kwwwwwwk.', '.kwmmmmwk.', '.kwmmmmwk.', '.kwwwwwwk.', '.kggggggk.', '..kkkkkk..', '..........'],
}

// Junta os pixels de cada cor num único caminho (bem mais leve que um <rect> por pixel).
export function camadasDoSprite(nome) {
  const grade = SPRITES[nome] ?? SPRITES.controle
  const caminhos = {}
  grade.forEach((linha, y) => {
    ;[...linha].forEach((letra, x) => {
      if (letra === '.') return
      caminhos[letra] = (caminhos[letra] ?? '') + `M${x} ${y}h1v1h-1z`
    })
  })
  return Object.entries(caminhos).map(([letra, d]) => ({ cor: PALETA_SPRITE[letra], d }))
}

// Gênero → desenho da capa. Gênero novo, cadastrado pelo administrador, usa o controle.
const SPRITE_DO_GENERO = {
  acao: 'espada',
  aventura: 'bau',
  corrida: 'bandeira',
  esporte: 'bola',
  estrategia: 'torre',
  luta: 'luva',
  plataforma: 'moeda',
  puzzle: 'pecas',
  rpg: 'pocao',
  tiro: 'nave',
}

const normalizar = (texto) => String(texto).normalize('NFD').replace(/[̀-ͯ]/g, '').toLowerCase()

// Aceita a lista de gêneros como textos (catálogo) ou objetos { nome } (detalhe).
export function spriteDosGeneros(generos = []) {
  for (const genero of generos) {
    const nome = normalizar(typeof genero === 'string' ? genero : genero?.nome ?? '')
    if (SPRITE_DO_GENERO[nome]) return SPRITE_DO_GENERO[nome]
  }
  return 'controle'
}

// ---------- Cores ----------
// Cada plataforma conhecida tem a sua cor; plataforma nova recebe uma cor fixa calculada pelo nome.
const COR_DA_PLATAFORMA = {
  'atari 2600': '#e0782f',
  'nintendo entertainment system': '#d6343c',
  'master system': '#2f6fe0',
  'mega drive': '#3446b0',
  'game boy': '#7f9a1a',
  'super nintendo': '#6b4fbb',
  'neo geo': '#c99714',
  playstation: '#1b9aa3',
  'nintendo 64': '#2f9d4a',
}
const PALETA_RESERVA = ['#6f2dbd', '#e0218a', '#00a6b4', '#f2994a', '#2d9c62', '#3d5af1', '#c0392b', '#8e44ad']

export function corDaPlataforma(nome = '') {
  const conhecida = COR_DA_PLATAFORMA[normalizar(nome)]
  if (conhecida) return conhecida
  const soma = [...nome].reduce((total, letra) => total + letra.charCodeAt(0), 0)
  return PALETA_RESERVA[soma % PALETA_RESERVA.length]
}

// Mistura uma cor com preto (fator 0 a 1): usada para o céu, as montanhas e o chão das capas.
export function escurecer(hex, fator) {
  const valor = parseInt(hex.slice(1), 16)
  const canal = (deslocamento) => Math.round(((valor >> deslocamento) & 255) * (1 - fator))
  return `rgb(${canal(16)}, ${canal(8)}, ${canal(0)})`
}

// Número "aleatório" fixo a partir de um texto: o mesmo jogo sempre tem as mesmas estrelas.
export function semente(texto = '') {
  let valor = 0
  for (const letra of String(texto)) valor = (valor * 31 + letra.charCodeAt(0)) % 2147483647
  valor = valor || 1
  return () => {
    valor = (valor * 16807) % 2147483647
    return valor / 2147483647
  }
}
