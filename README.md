# Instrumento de dimensionamento

Aplicação web e aplicação Windows Forms para o dimensionamento de filtros plantados de macrófitas e componentes associados ao tratamento de efluentes em meio rural.

## Conteúdo

- `SystemeEHeSA_V14/`: solução Visual Studio, aplicações WinForms, módulos BLL/CAD e scripts SQL.
- `index.html`: página inicial e catálogo dos módulos.
- `fundamentacao.html`: explicação dos quatro benefícios da página inicial e referências ambientais, legais e de planeamento de Angola.
- `especies/`: fichas botânicas com o papel das macrófitas nos filtros plantados e registos de localidades em Angola, assinalados como evidência documentada e não como mapas completos de distribuição.
- `modulos/`: página HTML independente para cada componente de cálculo.
- `legacy.html`: aplicação completa anterior, mantida para consultar o orçamento e preservar a compatibilidade.
- `assets/css/style.css`: estilos da aplicação web.
- `assets/js/app.js`: cálculos partilhados, idioma, orçamento e interações das páginas.
- `assets/fonts/`: fontes Roboto, Roboto Mono e STIX Two Math alojadas localmente; cada licença OFL está junto dos respetivos ficheiros.
- `assets/branding/`: imagem otimizada da paisagem para o banner inicial, emblema SystemEHeSA original e variante transparente para o cabeçalho.
- `LogoIP.jpg` e `images.jpg`: logótipos do Instituto Politécnico e da Universidade Kimpa Vita usados no cabeçalho institucional.
- `assets/macrophytes/`: fotografias usadas na galeria de macrófitas.
- `Thèse Fidele_janvier_2021_corrigée.docx`: documento de referência relacionado ao trabalho.

## Tecnologias

- C# / Windows Forms
- .NET Framework
- SQL Server
- Crystal Reports e RDLC
- HTML, CSS e JavaScript (GitHub Pages)

## Utilização da aplicação web

Abra um componente no catálogo da página inicial para trabalhar numa página própria. Preencha os campos e clique em **Calcular**; os resultados podem ser impressos e são ocultados quando os dados mudam. Os dados do primeiro andar ficam guardados neste navegador para permitir o cálculo do segundo andar noutra página. O orçamento legado está disponível no menu **Orçamento**.

O ecrã inicial segue a composição e paleta azul e verde da referência visual, com navegação responsiva para as ferramentas, resultados, relatórios e fundamentação. Os quatro benefícios ambientais e sociais abrem secções próprias em `fundamentacao.html`; os cartões de macrófitas abrem fichas em `especies/`. A fotografia de fundo mantém a proporção original e é servida numa cópia JPEG otimizada; o emblema fornecido é preservado em PNG, com uma cópia transparente para o cabeçalho. As fontes são servidas localmente para manter a apresentação consistente sem depender de serviços externos.
