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
- `assets/branding/`: imagem otimizada da paisagem para o banner inicial, emblema SystemEHeSA original e variante transparente para o cabeçalho; `favicon.png` e `favicon.ico` são usados como ícone do site nas abas do navegador.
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

## Créditos das fotografias de macrófitas

- As imagens de Arundo donax e Pennisetum purpureum foram extraídas da tese de referência do projeto; o céu original recebeu um realce tonal leve.
- A imagem de Cyperus papyrus é de wallygrom, publicada no [Flickr](https://www.flickr.com/photos/33037982@N04/6164529248) sob licença [CC BY-SA 2.0](https://creativecommons.org/licenses/by-sa/2.0/); foram ajustadas a nitidez e a cor do céu.
- A imagem de Typha capensis é de Dave Richardson, publicada no [iNaturalist](https://www.inaturalist.org/photos/108068876) sob licença [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/); foi redimensionada para a galeria. É ilustrativa e não representa o espécime registado no Moxico.

As fotografias processadas estão em `assets/macrophytes/`; os créditos e as licenças também são indicados nas páginas que exibem as imagens.
