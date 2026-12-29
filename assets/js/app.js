
document.querySelectorAll('.plant-photo img').forEach(img=>{
 const mostrar=()=>img.parentElement.classList.add('has-photo');
 img.addEventListener('load',mostrar);
 if(img.complete&&img.naturalWidth)mostrar();
});
const idiomasDisponiveis=['pt','en','fr','es'];
const preferencias=[...(navigator.languages||[]),navigator.language].filter(Boolean);
const localePreferido=preferencias.find(x=>idiomasDisponiveis.includes(x.toLowerCase().split('-')[0]))||'pt';
const idioma=localePreferido.toLowerCase().split('-')[0];
const traducoes={
en:{
'Ferramenta técnica · Angola':'Engineering tool · Angola','Início':'Home','Cálculo ▾':'Design ▾','Orçamento ▾':'Estimate ▾','Dégrilleur':'Bar screen','Filtro vertical 1.º andar (medido)':'Vertical filter, stage 1 (measured)','Filtro vertical 2.º andar (medido)':'Vertical filter, stage 2 (measured)','Filtro horizontal (medido)':'Horizontal filter (measured)','Filtro vertical 1.º andar (não medido)':'Vertical filter, stage 1 (estimated)','Filtro vertical 2.º andar (não medido)':'Vertical filter, stage 2 (estimated)','Filtro horizontal (não medido)':'Horizontal filter (estimated)','Tubagens':'Pipes','Caixa de chegada':'Inlet chamber','Caixa de repartição':'Distribution chamber','Vala de infiltração':'Infiltration trench','Atividades':'Activities','Custo estimado':'Cost estimate',
'Dimensionamento inteligente de filtros plantados':'Constructed wetland sizing tool','Uma ferramenta prática para dimensionar filtros verticais, horizontais, tubagens e anexos de tratamento, com valores iniciais fundamentados na tese de 2021.':'A practical tool for sizing vertical and horizontal filters, pipes and treatment components, with initial values based on the 2021 thesis.','Iniciar cálculo':'Start sizing','Ver custo estimado':'View cost estimate','Resumo rápido':'Quick summary','Modo':'Mode','Aguardar dados':'Waiting for data','Macrófitas em destaque':'Featured macrophytes','Espécies vegetais utilizadas em filtros plantados para tratamento de efluentes.':'Plant species used in constructed wetlands for wastewater treatment.','FOTOGRAFIA DA ESPÉCIE':'SPECIES PHOTO','Caniço-gigante · Bengo, Angola':'Giant reed · Bengo, Angola','Capim-elefante · Uíge, Angola':'Elephant grass · Uíge, Angola','Papiro · macrófita local':'Papyrus · local macrophyte','Taboas · macrófita local':'Cattails · local macrophyte','Fotografias e espécies: tese de referência, figuras 24, 48 e 49; recortes da prancha de espécies locais.':'Photos and species: reference thesis, figures 24, 48 and 49; crops from the local species plate.','Módulos de dimensionamento':'Sizing modules','Filtro vertical · 1.º andar':'Vertical filter · stage 1','Filtro vertical · 2.º andar':'Vertical filter · stage 2','Filtro horizontal':'Horizontal filter','DCO, DBO₅, MES, NTK e carga hidráulica.':'COD, BOD₅, TSS, TKN and hydraulic loading.','Refinamento do tratamento em série.':'Further treatment in series.','P-K-C*, retenção e carga transversal.':'P-K-C*, retention and cross-sectional loading.','Diâmetro, Manning, caudal e secção plena.':'Diameter, Manning, flow and full-flow section.','Valores de projeto devem ser validados por profissional habilitado antes da construção.':'Design values must be validated by a qualified professional before construction.',
'Dégrilleur (grelha manual)':'Bar screen (manual)','Filtro vertical, 1.º andar (efluente medido)':'Vertical filter, stage 1 (measured effluent)','Filtro vertical 2.º andar (medido)':'Vertical filter, stage 2 (measured)','Usa os dados do':'Uses data from','1.º andar':'stage 1','Filtro horizontal (medido), após reator UASB':'Horizontal filter (measured), after UASB reactor','Filtro vertical 1.º andar (não medido)':'Vertical filter, stage 1 (estimated)','Introduza as cargas por habitante adotadas no projeto.':'Enter the per-capita loads assumed for the design.','Filtro vertical 2.º andar (não medido)':'Vertical filter, stage 2 (estimated)','1.º andar não medido':'estimated stage 1','Filtro horizontal (não medido)':'Horizontal filter (estimated)','Levantamento topográfico':'Topographic survey','Terraplenagem':'Earthworks','Impermeabilização':'Waterproofing','Enchimento (materiais filtrantes)':'Filter media','Plantação de macrófitas':'Macrophyte planting','Tubagens e acessórios':'Pipes and fittings','Caixas em betão':'Concrete chambers','No':'In the','custo estimado':'cost estimate','a lista detalhada traz a unidade e o preço de referência.':'the itemized list includes units and reference prices.',
'Cliente':'Client','Projeto / local':'Project / site','Emitido por':'Issued by','IVA (%)':'VAT (%)','Adicionar linha':'Add item','Os preços sugeridos são os da tese (2021). Atualize-os antes de usar.':'Suggested prices are from the thesis (2021). Update them before use.','Atividade':'Activity','Outra atividade':'Other activity','Unidade':'Unit','Quantidade':'Quantity','Preço unitário (AOA)':'Unit price (AOA)','Adicionar':'Add','Retirar a última linha':'Remove last item','Câmbio (AOA por 1 €)':'Exchange rate (AOA per €1)','Orçamentos guardados':'Saved estimates','Ficam apenas neste navegador. Exporte uma cópia de segurança.':'Saved only in this browser. Export a backup.','Nome do orçamento':'Estimate name','Guardados':'Saved estimates','Guardar':'Save','Abrir':'Open','Eliminar':'Delete','Exportar ficheiro':'Export file','Importar ficheiro':'Import file','Imprimir ou guardar em PDF':'Print or save as PDF','Imprimir fatura / guardar em PDF':'Print invoice / save as PDF','Imprimir / guardar em PDF':'Print / save as PDF','Desenvolvimento técnico:':'Technical development:','Desenvolvimento da aplicação:':'Application development:','© 2026 SystemEHeSA · Todos os direitos reservados.':'© 2026 SystemEHeSA · All rights reserved.',
'Caudal de ponta (m³/s)':'Peak flow (m³/s)','Velocidade (m/s)':'Velocity (m/s)','Espessura das barras (mm)':'Bar thickness (mm)','Espaço entre barras (mm)':'Clear spacing (mm)','Coeficiente de colmatagem':'Clogging factor','Altura de água (m)':'Water depth (m)','Coeficiente de forma β':'Shape coefficient β','Inclinação (graus)':'Inclination (degrees)','População (EH)':'Population (PE)','Caudal médio diário (m³/d)':'Average daily flow (m³/d)','CBO₅ bruta (g/EH/d)':'Raw BOD₅ (g/PE/d)','Concentração a atingir (mg/L)':'Target concentration (mg/L)','Concentração de fundo C* (mg/L)':'Background concentration C* (mg/L)','kA (m/ano)':'kA (m/year)','Número P (P-k-C*)':'Number of cells P (P-k-C*)','Porosidade':'Porosity','Comprimento do compartimento (m)':'Cell length (m)','Largura do compartimento (m)':'Cell width (m)','Declive (m/m)':'Slope (m/m)','Coeficiente de Manning n':'Manning coefficient n','Rugosidade K (Strickler)':'Roughness K (Strickler)','CQO / DCO (mg/L)':'COD (mg/L)','CBO₅ / DBO₅ (mg/L)':'BOD₅ (mg/L)','SST / MES (mg/L)':'TSS (mg/L)','NTK (mg/L)':'TKN (mg/L)','Lâmina de água por descarga (m)':'Water depth per dose (m)','Cargas de referência':'Reference loads','Mínimas (como no programa)':'Minimum (as in desktop app)','Recomendadas (tese)':'Recommended (thesis)','CQO (g/EH/d)':'COD (g/PE/d)','CBO₅ (g/EH/d)':'BOD₅ (g/PE/d)','SST (g/EH/d)':'TSS (g/PE/d)','Tipo de tubagem':'Pipe type','Coletor da rede':'Network collector','Distribuidores, 1.º andar':'Distributors, stage 1','Repartidores, 1.º andar':'Distribution pipes, stage 1','Distribuidores, 2.º andar':'Distributors, stage 2','Repartidores, 2.º andar':'Distribution pipes, stage 2','Dimensões':'Dimensions','Automáticas':'Automatic','Manuais':'Manual','Forma':'Shape','Cilíndrica':'Cylindrical','Retangular':'Rectangular','Diâmetro (m), cilíndrica':'Diameter (m), cylindrical','Comprimento (m), retangular':'Length (m), rectangular','Largura (m), retangular':'Width (m), rectangular','Altura (m)':'Height (m)',
'Superfície da grelha':'Screen area','Razão O':'Open-area ratio O','Comprimento molhado':'Wetted length','Largura':'Width','Perda de carga':'Head loss','Altura máxima':'Maximum height','Fator limitante':'Limiting factor','Lado do compartimento quadrado':'Square cell side','Superfície de um compartimento':'Area per cell','Total (3 compartimentos)':'Total (3 cells)','Total (2 compartimentos)':'Total (2 cells)','Superfície por EH':'Area per PE','Volume por descarga':'Dose volume','Caudal de alimentação':'Feed flow','Descargas por dia':'Doses per day','Duração da alimentação':'Feeding duration','Roseaux estimados':'Estimated plants','Volume da camada filtrante':'Filter layer volume','Volume da camada de transição':'Transition layer volume','Volume da camada de drenagem':'Drainage layer volume','Volume por compartimento (sem revancha)':'Volume per cell (excluding freeboard)','Volume total (3 compartimentos)':'Total volume (3 cells)','Volume total (2 compartimentos)':'Total volume (2 cells)','Superfície total necessária':'Required total area','Total adotado':'Adopted total','Necessária por compartimento':'Required per cell','Compartimento adotado':'Adopted cell','Carga hidráulica':'Hydraulic loading','Tempo de retenção':'Retention time','Carga orgânica':'Organic loading','CBO₅ à saída do UASB':'BOD₅ after UASB','Concentração à saída do UASB':'Concentration after UASB','Comprimento de cada compartimento':'Length per cell','Largura de cada compartimento':'Width per cell','Carga na secção transversal':'Cross-sectional loading','Volume da camada saturada (0,50 m)':'Saturated layer volume (0.50 m)','Volume da camada de transição (0,10 m)':'Transition layer volume (0.10 m)','Verifique os dados':'Check the input data','Preencha os dados':'Enter the data','todos com valores positivos':'all values must be positive','todos os valores devem ser positivos (inclinação até 90°)':'all values must be positive (inclination up to 90°)','Dados incompletos':'Incomplete data','Ação':'Action','Verificar os campos':'Check the fields',
'Área':'Area','Volume':'Volume','Selecionar ...':'Select ...','— escolha uma atividade —':'— choose an activity —','Preparação e terraplenagem':'Site preparation and earthworks','Canalizações':'Piping','Maçonaria e equipamentos anexos':'Masonry and auxiliary equipment','Enchimento FV 1.º andar':'Stage 1 vertical filter media','Enchimento FV 2.º andar':'Stage 2 vertical filter media','Equipamentos diversos':'Miscellaneous equipment'
},
fr:{
'Ferramenta técnica · Angola':'Outil d’ingénierie · Angola','Início':'Accueil','Cálculo ▾':'Calcul ▾','Orçamento ▾':'Devis ▾','Dégrilleur':'Dégrilleur','Filtro vertical 1.º andar (medido)':'Filtre vertical, 1er étage (mesuré)','Filtro vertical 2.º andar (medido)':'Filtre vertical, 2e étage (mesuré)','Filtro horizontal (medido)':'Filtre horizontal (mesuré)','Filtro vertical 1.º andar (não medido)':'Filtre vertical, 1er étage (estimé)','Filtro vertical 2.º andar (não medido)':'Filtre vertical, 2e étage (estimé)','Filtro horizontal (não medido)':'Filtre horizontal (estimé)','Tubagens':'Canalisations','Caixa de chegada':'Regard d’arrivée','Caixa de repartição':'Regard de répartition','Vala de infiltração':'Noue d’infiltration','Atividades':'Activités','Custo estimado':'Coût estimatif',
'Dimensionamento inteligente de filtros plantados':'Outil de dimensionnement des filtres plantés','Uma ferramenta prática para dimensionar filtros verticais, horizontais, tubagens e anexos de tratamento, com valores iniciais fundamentados na tese de 2021.':'Un outil pratique pour dimensionner les filtres verticaux et horizontaux, les canalisations et les ouvrages annexes, avec des valeurs initiales issues de la thèse de 2021.','Iniciar cálculo':'Commencer le calcul','Ver custo estimado':'Voir le coût estimatif','Resumo rápido':'Résumé rapide','Modo':'Mode','Aguardar dados':'En attente de données','Macrófitas em destaque':'Macrophytes à la une','Espécies vegetais utilizadas em filtros plantados para tratamento de efluentes.':'Espèces végétales utilisées dans les filtres plantés pour traiter les effluents.','FOTOGRAFIA DA ESPÉCIE':'PHOTO DE L’ESPÈCE','Caniço-gigante · Bengo, Angola':'Canne de Provence · Bengo, Angola','Capim-elefante · Uíge, Angola':'Herbe à éléphant · Uíge, Angola','Papiro · macrófita local':'Papyrus · macrophyte locale','Taboas · macrófita local':'Massette · macrophyte locale','Fotografias e espécies: tese de referência, figuras 24, 48 e 49; recortes da prancha de espécies locais.':'Photos et espèces : thèse de référence, figures 24, 48 et 49 ; extraits de la planche des espèces locales.','Módulos de dimensionamento':'Modules de dimensionnement','Filtro vertical · 1.º andar':'Filtre vertical · 1er étage','Filtro vertical · 2.º andar':'Filtre vertical · 2e étage','Filtro horizontal':'Filtre horizontal','DCO, DBO₅, MES, NTK e carga hidráulica.':'DCO, DBO₅, MES, NTK et charge hydraulique.','Refinamento do tratamento em série.':'Affinage du traitement en série.','P-K-C*, retenção e carga transversal.':'P-K-C*, rétention et charge transversale.','Diâmetro, Manning, caudal e secção plena.':'Diamètre, Manning, débit et section pleine.','Valores de projeto devem ser validados por profissional habilitado antes da construção.':'Les valeurs de conception doivent être vérifiées par un professionnel qualifié avant la construction.',
'Dégrilleur (grelha manual)':'Dégrilleur manuel','Filtro vertical, 1.º andar (efluente medido)':'Filtre vertical, 1er étage (effluent mesuré)','Filtro vertical 2.º andar (medido)':'Filtre vertical, 2e étage (mesuré)','Usa os dados do':'Utilise les données du','1.º andar':'1er étage','Filtro horizontal (medido), após reator UASB':'Filtre horizontal (mesuré), après réacteur UASB','Filtro vertical 1.º andar (não medido)':'Filtre vertical, 1er étage (estimé)','Introduza as cargas por habitante adotadas no projeto.':'Saisissez les charges par habitant retenues pour le projet.','Filtro vertical 2.º andar (não medido)':'Filtre vertical, 2e étage (estimé)','1.º andar não medido':'1er étage estimé','Filtro horizontal (não medido)':'Filtre horizontal (estimé)','Levantamento topográfico':'Levé topographique','Terraplenagem':'Terrassement','Impermeabilização':'Étanchéité','Enchimento (materiais filtrantes)':'Remplissage (matériaux filtrants)','Plantação de macrófitas':'Plantation de macrophytes','Tubagens e acessórios':'Canalisations et accessoires','Caixas em betão':'Regards en béton','No':'Dans le','custo estimado':'coût estimatif','a lista detalhada traz a unidade e o preço de referência.':'la liste détaillée indique l’unité et le prix de référence.',
'Cliente':'Client','Projeto / local':'Projet / site','Emitido por':'Émis par','IVA (%)':'TVA (%)','Adicionar linha':'Ajouter une ligne','Os preços sugeridos são os da tese (2021). Atualize-os antes de usar.':'Les prix proposés proviennent de la thèse (2021). Actualisez-les avant utilisation.','Atividade':'Activité','Outra atividade':'Autre activité','Unidade':'Unité','Quantidade':'Quantité','Preço unitário (AOA)':'Prix unitaire (AOA)','Adicionar':'Ajouter','Retirar a última linha':'Retirer la dernière ligne','Câmbio (AOA por 1 €)':'Taux de change (AOA pour 1 €)','Orçamentos guardados':'Devis enregistrés','Ficam apenas neste navegador. Exporte uma cópia de segurança.':'Enregistrés uniquement dans ce navigateur. Exportez une copie de sauvegarde.','Nome do orçamento':'Nom du devis','Guardados':'Enregistrés','Guardar':'Enregistrer','Abrir':'Ouvrir','Eliminar':'Supprimer','Exportar ficheiro':'Exporter le fichier','Importar ficheiro':'Importer un fichier','Imprimir ou guardar em PDF':'Imprimer ou enregistrer en PDF','Imprimir fatura / guardar em PDF':'Imprimer la facture / enregistrer en PDF','Imprimir / guardar em PDF':'Imprimer / enregistrer en PDF','Desenvolvimento técnico:':'Développement technique :','Desenvolvimento da aplicação:':'Développement de l’application :','© 2026 SystemEHeSA · Todos os direitos reservados.':'© 2026 SystemEHeSA · Tous droits réservés.',
'Caudal de ponta (m³/s)':'Débit de pointe (m³/s)','Velocidade (m/s)':'Vitesse (m/s)','Espessura das barras (mm)':'Épaisseur des barreaux (mm)','Espaço entre barras (mm)':'Écartement des barreaux (mm)','Coeficiente de colmatagem':'Coefficient de colmatage','Altura de água (m)':'Tirant d’eau (m)','Coeficiente de forma β':'Coefficient de forme β','Inclinação (graus)':'Inclinaison (degrés)','População (EH)':'Population (EH)','Caudal médio diário (m³/d)':'Débit journalier moyen (m³/j)','CBO₅ bruta (g/EH/d)':'DBO₅ brute (g/EH/j)','Concentração a atingir (mg/L)':'Concentration visée (mg/L)','Concentração de fundo C* (mg/L)':'Concentration de fond C* (mg/L)','kA (m/ano)':'kA (m/an)','Número P (P-k-C*)':'Nombre de cellules P (P-k-C*)','Porosidade':'Porosité','Comprimento do compartimento (m)':'Longueur du compartiment (m)','Largura do compartimento (m)':'Largeur du compartiment (m)','Declive (m/m)':'Pente (m/m)','Coeficiente de Manning n':'Coefficient de Manning n','Rugosidade K (Strickler)':'Rugosité K (Strickler)','CQO / DCO (mg/L)':'DCO (mg/L)','CBO₅ / DBO₅ (mg/L)':'DBO₅ (mg/L)','SST / MES (mg/L)':'MES (mg/L)','NTK (mg/L)':'NTK (mg/L)','Lâmina de água por descarga (m)':'Lame d’eau par bâchée (m)','Cargas de referência':'Charges de référence','Mínimas (como no programa)':'Minimales (comme dans le programme)','Recomendadas (tese)':'Recommandées (thèse)','CQO (g/EH/d)':'DCO (g/EH/j)','CBO₅ (g/EH/d)':'DBO₅ (g/EH/j)','SST (g/EH/d)':'MES (g/EH/j)','Tipo de tubagem':'Type de canalisation','Coletor da rede':'Collecteur du réseau','Distribuidores, 1.º andar':'Distributeurs, 1er étage','Repartidores, 1.º andar':'Répartiteurs, 1er étage','Distribuidores, 2.º andar':'Distributeurs, 2e étage','Repartidores, 2.º andar':'Répartiteurs, 2e étage','Dimensões':'Dimensions','Automáticas':'Automatiques','Manuais':'Manuelles','Forma':'Forme','Cilíndrica':'Cylindrique','Retangular':'Rectangulaire','Diâmetro (m), cilíndrica':'Diamètre (m), cylindrique','Comprimento (m), retangular':'Longueur (m), rectangulaire','Largura (m), retangular':'Largeur (m), rectangulaire','Altura (m)':'Hauteur (m)',
'Superfície da grelha':'Surface de la grille','Razão O':'Rapport O','Comprimento molhado':'Longueur mouillée','Largura':'Largeur','Perda de carga':'Perte de charge','Altura máxima':'Hauteur maximale','Fator limitante':'Facteur limitant','Lado do compartimento quadrado':'Côté du compartiment carré','Superfície de um compartimento':'Surface d’un compartiment','Total (3 compartimentos)':'Total (3 compartiments)','Total (2 compartimentos)':'Total (2 compartiments)','Superfície por EH':'Surface par EH','Volume por descarga':'Volume par bâchée','Caudal de alimentação':'Débit d’alimentation','Descargas por dia':'Bâchées par jour','Duração da alimentação':'Durée d’alimentation','Roseaux estimados':'Roseaux estimés','Volume da camada filtrante':'Volume de la couche filtrante','Volume da camada de transição':'Volume de la couche de transition','Volume da camada de drenagem':'Volume de la couche drainante','Volume por compartimento (sem revancha)':'Volume par compartiment (hors revanche)','Volume total (3 compartimentos)':'Volume total (3 compartiments)','Volume total (2 compartimentos)':'Volume total (2 compartiments)','Superfície total necessária':'Surface totale requise','Total adotado':'Total retenu','Necessária por compartimento':'Requise par compartiment','Compartimento adotado':'Compartiment retenu','Carga hidráulica':'Charge hydraulique','Tempo de retenção':'Temps de séjour','Carga orgânica':'Charge organique','CBO₅ à saída do UASB':'DBO₅ en sortie du réacteur UASB','Comprimento de cada compartimento':'Longueur de chaque compartiment','Largura de cada compartimento':'Largeur de chaque compartiment','Carga na secção transversal':'Charge sur la section transversale','Volume da camada saturada (0,50 m)':'Volume de la couche saturée (0,50 m)','Volume da camada de transição (0,10 m)':'Volume de la couche de transition (0,10 m)','Verifique os dados':'Vérifiez les données','Preencha os dados':'Saisissez les données','todos com valores positivos':'toutes les valeurs doivent être positives','todos os valores devem ser positivos (inclinação até 90°)':'toutes les valeurs doivent être positives (inclinaison jusqu’à 90°)','Dados incompletos':'Données incomplètes','Ação':'Action','Verificar os campos':'Vérifiez les champs',
'Área':'Surface','Volume':'Volume','— escolha uma atividade —':'— choisir une activité —','Preparação e terraplenagem':'Préparation et terrassement','Canalizações':'Canalisations','Maçonaria e equipamentos anexos':'Maçonnerie et équipements annexes','Enchimento FV 1.º andar':'Remplissage filtre vertical 1er étage','Enchimento FV 2.º andar':'Remplissage filtre vertical 2e étage','Equipamentos diversos':'Équipements divers'
},
es:{
'Ferramenta técnica · Angola':'Herramienta técnica · Angola','Início':'Inicio','Cálculo ▾':'Cálculo ▾','Orçamento ▾':'Presupuesto ▾','Dégrilleur':'Reja manual','Filtro vertical 1.º andar (medido)':'Filtro vertical, etapa 1 (medido)','Filtro vertical 2.º andar (medido)':'Filtro vertical, etapa 2 (medido)','Filtro horizontal (medido)':'Filtro horizontal (medido)','Filtro vertical 1.º andar (não medido)':'Filtro vertical, etapa 1 (estimado)','Filtro vertical 2.º andar (não medido)':'Filtro vertical, etapa 2 (estimado)','Filtro horizontal (não medido)':'Filtro horizontal (estimado)','Tubagens':'Tuberías','Caixa de chegada':'Cámara de entrada','Caixa de repartição':'Cámara de distribución','Vala de infiltração':'Zanja de infiltración','Atividades':'Actividades','Custo estimado':'Costo estimado',
'Dimensionamento inteligente de filtros plantados':'Herramienta de dimensionamiento de filtros plantados','Uma ferramenta prática para dimensionar filtros verticais, horizontais, tubagens e anexos de tratamento, com valores iniciais fundamentados na tese de 2021.':'Herramienta práctica para dimensionar filtros verticales y horizontales, tuberías y estructuras auxiliares, con valores iniciales basados en la tesis de 2021.','Iniciar cálculo':'Iniciar cálculo','Ver custo estimado':'Ver costo estimado','Resumo rápido':'Resumen rápido','Modo':'Modo','Aguardar dados':'Esperando datos','Macrófitas em destaque':'Macrófitas destacadas','Espécies vegetais utilizadas em filtros plantados para tratamento de efluentes.':'Especies vegetales utilizadas en filtros plantados para tratar efluentes.','FOTOGRAFIA DA ESPÉCIE':'FOTO DE LA ESPECIE','Caniço-gigante · Bengo, Angola':'Caña gigante · Bengo, Angola','Capim-elefante · Uíge, Angola':'Pasto elefante · Uíge, Angola','Papiro · macrófita local':'Papiro · macrófita local','Taboas · macrófita local':'Eneas · macrófita local','Fotografias e espécies: tese de referência, figuras 24, 48 e 49; recortes da prancha de espécies locais.':'Fotos y especies: tesis de referencia, figuras 24, 48 y 49; recortes de la lámina de especies locales.','Módulos de dimensionamento':'Módulos de dimensionamiento','Filtro vertical · 1.º andar':'Filtro vertical · etapa 1','Filtro vertical · 2.º andar':'Filtro vertical · etapa 2','Filtro horizontal':'Filtro horizontal','DCO, DBO₅, MES, NTK e carga hidráulica.':'DQO, DBO₅, SST, NTK y carga hidráulica.','Refinamento do tratamento em série.':'Refinamiento del tratamiento en serie.','P-K-C*, retenção e carga transversal.':'P-K-C*, retención y carga transversal.','Diâmetro, Manning, caudal e secção plena.':'Diámetro, Manning, caudal y sección llena.','Valores de projeto devem ser validados por profissional habilitado antes da construção.':'Un profesional cualificado debe validar los valores de diseño antes de construir.',
'Dégrilleur (grelha manual)':'Reja manual','Filtro vertical, 1.º andar (efluente medido)':'Filtro vertical, etapa 1 (efluente medido)','Filtro vertical 2.º andar (medido)':'Filtro vertical, etapa 2 (medido)','Usa os dados do':'Usa los datos de','1.º andar':'etapa 1','Filtro horizontal (medido), após reator UASB':'Filtro horizontal (medido), después del reactor UASB','Filtro vertical 1.º andar (não medido)':'Filtro vertical, etapa 1 (estimado)','Introduza as cargas por habitante adotadas no projeto.':'Introduzca las cargas por habitante previstas en el diseño.','Filtro vertical 2.º andar (não medido)':'Filtro vertical, etapa 2 (estimado)','1.º andar não medido':'etapa 1 estimada','Filtro horizontal (não medido)':'Filtro horizontal (estimado)','Levantamento topográfico':'Levantamiento topográfico','Terraplenagem':'Movimiento de tierras','Impermeabilização':'Impermeabilización','Enchimento (materiais filtrantes)':'Relleno (materiales filtrantes)','Plantação de macrófitas':'Plantación de macrófitas','Tubagens e acessórios':'Tuberías y accesorios','Caixas em betão':'Cámaras de hormigón','No':'En el','custo estimado':'costo estimado','a lista detalhada traz a unidade e o preço de referência.':'la lista detallada muestra la unidad y el precio de referencia.',
'Cliente':'Cliente','Projeto / local':'Proyecto / lugar','Emitido por':'Emitido por','IVA (%)':'IVA (%)','Adicionar linha':'Añadir partida','Os preços sugeridos são os da tese (2021). Atualize-os antes de usar.':'Los precios sugeridos proceden de la tesis (2021). Actualícelos antes de usarlos.','Atividade':'Actividad','Outra atividade':'Otra actividad','Unidade':'Unidad','Quantidade':'Cantidad','Preço unitário (AOA)':'Precio unitario (AOA)','Adicionar':'Añadir','Retirar a última linha':'Eliminar la última partida','Câmbio (AOA por 1 €)':'Tipo de cambio (AOA por 1 €)','Orçamentos guardados':'Presupuestos guardados','Ficam apenas neste navegador. Exporte uma cópia de segurança.':'Se guardan solo en este navegador. Exporte una copia de seguridad.','Nome do orçamento':'Nombre del presupuesto','Guardados':'Guardados','Guardar':'Guardar','Abrir':'Abrir','Eliminar':'Eliminar','Exportar ficheiro':'Exportar archivo','Importar ficheiro':'Importar archivo','Imprimir ou guardar em PDF':'Imprimir o guardar como PDF','Imprimir fatura / guardar em PDF':'Imprimir factura / guardar como PDF','Imprimir / guardar em PDF':'Imprimir / guardar como PDF','Desenvolvimento técnico:':'Desarrollo técnico:','Desenvolvimento da aplicação:':'Desarrollo de la aplicación:','© 2026 SystemEHeSA · Todos os direitos reservados.':'© 2026 SystemEHeSA · Todos los derechos reservados.',
'Caudal de ponta (m³/s)':'Caudal punta (m³/s)','Velocidade (m/s)':'Velocidad (m/s)','Espessura das barras (mm)':'Espesor de las barras (mm)','Espaço entre barras (mm)':'Espacio entre barras (mm)','Coeficiente de colmatagem':'Coeficiente de obstrucción','Altura de água (m)':'Altura de agua (m)','Coeficiente de forma β':'Coeficiente de forma β','Inclinação (graus)':'Inclinación (grados)','População (EH)':'Población (HE)','Caudal médio diário (m³/d)':'Caudal medio diario (m³/d)','CBO₅ bruta (g/EH/d)':'DBO₅ bruta (g/HE/d)','Concentração a atingir (mg/L)':'Concentración objetivo (mg/L)','Concentração de fundo C* (mg/L)':'Concentración de fondo C* (mg/L)','kA (m/ano)':'kA (m/año)','Número P (P-k-C*)':'Número de celdas P (P-k-C*)','Porosidade':'Porosidad','Comprimento do compartimento (m)':'Longitud de la celda (m)','Largura do compartimento (m)':'Anchura de la celda (m)','Declive (m/m)':'Pendiente (m/m)','Coeficiente de Manning n':'Coeficiente de Manning n','Rugosidade K (Strickler)':'Rugosidad K (Strickler)','CQO / DCO (mg/L)':'DQO (mg/L)','CBO₅ / DBO₅ (mg/L)':'DBO₅ (mg/L)','SST / MES (mg/L)':'SST (mg/L)','NTK (mg/L)':'NTK (mg/L)','Lâmina de água por descarga (m)':'Lámina de agua por descarga (m)','Cargas de referência':'Cargas de referencia','Mínimas (como no programa)':'Mínimas (como en el programa)','Recomendadas (tese)':'Recomendadas (tesis)','CQO (g/EH/d)':'DQO (g/HE/d)','CBO₅ (g/EH/d)':'DBO₅ (g/HE/d)','SST (g/EH/d)':'SST (g/HE/d)','Tipo de tubagem':'Tipo de tubería','Coletor da rede':'Colector de la red','Distribuidores, 1.º andar':'Distribuidores, etapa 1','Repartidores, 1.º andar':'Repartidores, etapa 1','Distribuidores, 2.º andar':'Distribuidores, etapa 2','Repartidores, 2.º andar':'Repartidores, etapa 2','Dimensões':'Dimensiones','Automáticas':'Automáticas','Manuais':'Manuales','Forma':'Forma','Cilíndrica':'Cilíndrica','Retangular':'Rectangular','Diâmetro (m), cilíndrica':'Diámetro (m), cilíndrica','Comprimento (m), retangular':'Longitud (m), rectangular','Largura (m), retangular':'Anchura (m), rectangular','Altura (m)':'Altura (m)',
'Superfície da grelha':'Área de la reja','Razão O':'Relación de área abierta O','Comprimento molhado':'Longitud mojada','Largura':'Anchura','Perda de carga':'Pérdida de carga','Altura máxima':'Altura máxima','Fator limitante':'Factor limitante','Lado do compartimento quadrado':'Lado de la celda cuadrada','Superfície de um compartimento':'Área por celda','Total (3 compartimentos)':'Total (3 celdas)','Total (2 compartimentos)':'Total (2 celdas)','Superfície por EH':'Área por HE','Volume por descarga':'Volumen por descarga','Caudal de alimentação':'Caudal de alimentación','Descargas por dia':'Descargas por día','Duração da alimentação':'Duración de la alimentación','Roseaux estimados':'Plantas estimadas','Volume da camada filtrante':'Volumen de la capa filtrante','Volume da camada de transição':'Volumen de la capa de transición','Volume da camada de drenagem':'Volumen de la capa de drenaje','Volume por compartimento (sem revancha)':'Volumen por celda (sin resguardo)','Volume total (3 compartimentos)':'Volumen total (3 celdas)','Volume total (2 compartimentos)':'Volumen total (2 celdas)','Superfície total necessária':'Área total necesaria','Total adotado':'Total adoptado','Necessária por compartimento':'Necesaria por celda','Compartimento adotado':'Celda adoptada','Carga hidráulica':'Carga hidráulica','Tempo de retenção':'Tiempo de retención','Carga orgânica':'Carga orgánica','CBO₅ à saída do UASB':'DBO₅ a la salida del UASB','Comprimento de cada compartimento':'Longitud de cada celda','Largura de cada compartimento':'Anchura de cada celda','Carga na secção transversal':'Carga en la sección transversal','Volume da camada saturada (0,50 m)':'Volumen de la capa saturada (0,50 m)','Volume da camada de transição (0,10 m)':'Volumen de la capa de transición (0,10 m)','Verifique os dados':'Compruebe los datos','Preencha os dados':'Complete los datos','todos com valores positivos':'todos deben ser valores positivos','todos os valores devem ser positivos (inclinação até 90°)':'todos los valores deben ser positivos (inclinación hasta 90°)','Dados incompletos':'Datos incompletos','Ação':'Acción','Verificar os campos':'Revise los campos',
'Área':'Área','Volume':'Volumen','— escolha uma atividade —':'— elija una actividad —','Preparação e terraplenagem':'Preparación del terreno y movimiento de tierras','Canalizações':'Tuberías','Maçonaria e equipamentos anexos':'Obra y equipos auxiliares','Enchimento FV 1.º andar':'Material filtrante FV etapa 1','Enchimento FV 2.º andar':'Material filtrante FV etapa 2','Equipamentos diversos':'Equipos diversos'
}
};
const traducoesExtras={
en:{
'Referência':'Reference','Data':'Date','Orçamento (fatura proforma)':'Estimate (pro forma invoice)','Documento estimativo. Não substitui uma fatura fiscal.':'Estimate only. This document is not a tax invoice.','N.º':'No.','Designação':'Description','Unid.':'Unit','Qtd.':'Qty.','P. unit. (AOA)':'Unit price (AOA)','Total (AOA)':'Total (AOA)','Total sem IVA':'Subtotal before VAT','Total com IVA':'Total including VAT','Equivalente em euros':'Equivalent in euros','O emissor: ______________________':'Issued by: ______________________','O cliente: ______________________':'Client: ______________________','Sem IVA:':'Subtotal:','IVA:':'VAT:','Total:':'Total:','carga':'loading','carga ':'loading ','à saída do 1.º andar':'at stage 1 outlet','no efluente tratado':'in treated effluent','Superfície segundo':'Area according to','INSUFICIENTE':'INSUFFICIENT','Referência:':'Reference:','Emissão':'Issue date','ORCAMENTO':'ESTIMATE',
'Indique um nome e adicione pelo menos uma linha.':'Enter a name and add at least one item.','Já existe um orçamento com este nome. Clique em Guardar outra vez para o substituir.':'An estimate with this name already exists. Click Save again to replace it.','Orçamento guardado.':'Estimate saved.','Não foi possível guardar. Use Exportar ficheiro.':'Could not save. Use Export file.','Não foi possível ler os orçamentos guardados.':'Could not read saved estimates.','Não foi possível abrir.':'Could not open the estimate.','Clique em Eliminar outra vez para apagar':'Click Delete again to remove','Não foi possível eliminar.':'Could not delete the estimate.','Escolha uma atividade ou escreva outra.':'Choose an activity or enter a custom one.','Orçamento aberto.':'Estimate opened.','Orçamento eliminado.':'Estimate deleted.','Ficheiro inválido.':'Invalid file.','Ficheiro importado. Clique em Guardar para o manter.':'File imported. Click Save to keep it.','Não foi possível ler os orçamentos guardados.':'Could not read saved estimates.','Não foi possível guardar. Use Exportar ficheiro.':'Could not save. Use Export file.',
'Estaleiro, desmatação, decapagem e drenagem do terreno':'Site setup, clearing, topsoil removal and drainage','Terraplenagem em massa':'Bulk earthworks','Escavação de valas para tubagens':'Pipe trench excavation','Evacuação de terras sobrantes':'Removal of excess soil','Caminho de acesso e áreas de circulação':'Access road and circulation areas','Tubagem PVC DN63, fornecimento e assentamento':'PVC DN63 pipe, supply and installation','Tubagem PVC DN125, fornecimento e assentamento':'PVC DN125 pipe, supply and installation','Caixas de distribuição, recolha, visita e sifonagem':'Distribution, collection, inspection and siphon chambers','Canal de gradagem, dégrilleur e medidor Venturi':'Screening channel, bar screen and Venturi meter','Geomembrana PEAD 1,5 mm com geotêxtil':'1.5 mm HDPE geomembrane with geotextile','Material drenante 2/8, 0,50 m':'2/8 drainage aggregate, 0.50 m','Material drenante 3/20, 0,15 m':'3/20 transition aggregate, 0.15 m','Material drenante 20/60, 0,25 m':'20/60 drainage aggregate, 0.25 m','Argila, espalhamento e compactação':'Clay, spreading and compaction','Distribuição em inox DN40 e DN32':'Stainless-steel DN40 and DN32 distribution pipes','Placas anti-escavação em betão':'Concrete anti-digging slabs','Drenos PEAD DN110 e DN125':'HDPE DN110 and DN125 drains','Tubos de ventilação DN100 e DN65':'DN100 and DN65 ventilation pipes','Chapéus de ventilação em inox':'Stainless-steel ventilation caps','Areia siliciosa de aluvião, 0,30 m':'Alluvial silica sand, 0.30 m','Material drenante 5/10, 0,15 m':'5/10 transition aggregate, 0.15 m','Material drenante 20/40, 0,25 m':'20/40 drainage aggregate, 0.25 m','Distribuição em inox DN50 e DN32':'Stainless-steel DN50 and DN32 distribution pipes','Suportes em inox para tubos de repartição':'Stainless-steel supports for distribution pipes','Descarregador (trop-plein) em betão armado':'Reinforced-concrete overflow','Canal Venturi':'Venturi channel','Sifão auto-ferrante':'Self-priming siphon','Arrelvamento de taludes e envolvente':'Grass planting on slopes and surroundings','Plantação (macrófitas)':'Planting (macrophytes)','Válvula antirretorno DN63':'DN63 check valve','Vedação e portão':'Fence and gate','Tampas, arranjos exteriores e diversos':'Covers, external works and miscellaneous',
'DCO':'COD','DBO5':'BOD₅','MES':'TSS','NTK':'TKN','Superfície segundo DCO':'Area according to COD','Superfície segundo DBO5':'Area according to BOD₅','Superfície segundo MES':'Area according to TSS','Superfície segundo NTK':'Area according to TKN'
},
fr:{
'Referência':'Référence','Data':'Date','Orçamento (fatura proforma)':'Devis (facture pro forma)','Documento estimativo. Não substitui uma fatura fiscal.':'Document estimatif. Ne remplace pas une facture fiscale.','N.º':'N°','Designação':'Désignation','Unid.':'Unité','Qtd.':'Qté','P. unit. (AOA)':'Prix unit. (AOA)','Total (AOA)':'Total (AOA)','Total sem IVA':'Total hors TVA','Total com IVA':'Total TTC','Equivalente em euros':'Équivalent en euros','O emissor: ______________________':'Émetteur : ______________________','O cliente: ______________________':'Client : ______________________','Sem IVA:':'Hors TVA :','IVA:':'TVA :','Total:':'Total :','carga':'charge','carga ':'charge ','à saída do 1.º andar':'en sortie du 1er étage','no efluente tratado':'dans l’effluent traité','Superfície segundo':'Surface selon','INSUFICIENTE':'INSUFFISANT','ORCAMENTO':'DEVIS',
'Indique um nome e adicione pelo menos uma linha.':'Saisissez un nom et ajoutez au moins une ligne.','Já existe um orçamento com este nome. Clique em Guardar outra vez para o substituir.':'Un devis porte déjà ce nom. Cliquez à nouveau sur Enregistrer pour le remplacer.','Orçamento guardado.':'Devis enregistré.','Não foi possível guardar. Use Exportar ficheiro.':'Impossible d’enregistrer. Utilisez Exporter le fichier.','Não foi possível ler os orçamentos guardados.':'Impossible de lire les devis enregistrés.','Não foi possível abrir.':'Impossible d’ouvrir le devis.','Clique em Eliminar outra vez para apagar':'Cliquez à nouveau sur Supprimer pour effacer','Não foi possível eliminar.':'Impossible de supprimer le devis.','Escolha uma atividade ou escreva outra.':'Choisissez une activité ou saisissez-en une autre.','Orçamento aberto.':'Devis ouvert.','Orçamento eliminado.':'Devis supprimé.','Ficheiro inválido.':'Fichier invalide.','Ficheiro importado. Clique em Guardar para o manter.':'Fichier importé. Cliquez sur Enregistrer pour le conserver.',
'Estaleiro, desmatação, decapagem e drenagem do terreno':'Installation, débroussaillage, décapage et drainage du terrain','Terraplenagem em massa':'Terrassement en masse','Escavação de valas para tubagens':'Fouille de tranchées pour canalisations','Evacuação de terras sobrantes':'Évacuation des déblais excédentaires','Caminho de acesso e áreas de circulação':'Voie d’accès et zones de circulation','Tubagem PVC DN63, fornecimento e assentamento':'Canalisation PVC DN63, fourniture et pose','Tubagem PVC DN125, fornecimento e assentamento':'Canalisation PVC DN125, fourniture et pose','Caixas de distribuição, recolha, visita e sifonagem':'Regards de distribution, collecte, visite et siphonage','Canal de gradagem, dégrilleur e medidor Venturi':'Canal de dégrillage, dégrilleur et venturi','Geomembrana PEAD 1,5 mm com geotêxtil':'Géomembrane PEHD 1,5 mm avec géotextile','Material drenante 2/8, 0,50 m':'Matériau drainant 2/8, 0,50 m','Material drenante 3/20, 0,15 m':'Matériau de transition 3/20, 0,15 m','Material drenante 20/60, 0,25 m':'Matériau drainant 20/60, 0,25 m','Argila, espalhamento e compactação':'Argile, épandage et compactage','Distribuição em inox DN40 e DN32':'Distribution inox DN40 et DN32','Placas anti-escavação em betão':'Dalles anti-fouissement en béton','Drenos PEAD DN110 e DN125':'Drains PEHD DN110 et DN125','Tubos de ventilação DN100 e DN65':'Tuyaux de ventilation DN100 et DN65','Chapéus de ventilação em inox':'Chapeaux de ventilation en inox','Areia siliciosa de aluvião, 0,30 m':'Sable siliceux alluvionnaire, 0,30 m','Material drenante 5/10, 0,15 m':'Matériau de transition 5/10, 0,15 m','Material drenante 20/40, 0,25 m':'Matériau drainant 20/40, 0,25 m','Distribuição em inox DN50 e DN32':'Distribution inox DN50 et DN32','Suportes em inox para tubos de repartição':'Supports inox pour conduites de répartition','Descarregador (trop-plein) em betão armado':'Déversoir en béton armé','Canal Venturi':'Canal Venturi','Sifão auto-ferrante':'Siphon auto-amorçant','Arrelvamento de taludes e envolvente':'Engazonnement des talus et abords','Plantação (macrófitas)':'Plantation (macrophytes)','Válvula antirretorno DN63':'Clapet anti-retour DN63','Vedação e portão':'Clôture et portail','Tampas, arranjos exteriores e diversos':'Couvercles, aménagements extérieurs et divers',
'DCO':'DCO','DBO5':'DBO₅','MES':'MES','NTK':'NTK','Superfície segundo DCO':'Surface selon DCO','Superfície segundo DBO5':'Surface selon DBO₅','Superfície segundo MES':'Surface selon MES','Superfície segundo NTK':'Surface selon NTK'
},
es:{
'Referência':'Referencia','Data':'Fecha','Orçamento (fatura proforma)':'Presupuesto (factura pro forma)','Documento estimativo. Não substitui uma fatura fiscal.':'Documento estimativo. No sustituye a una factura fiscal.','N.º':'N.º','Designação':'Descripción','Unid.':'Unidad','Qtd.':'Cant.','P. unit. (AOA)':'Precio unit. (AOA)','Total (AOA)':'Total (AOA)','Total sem IVA':'Subtotal sin IVA','Total com IVA':'Total con IVA','Equivalente em euros':'Equivalente en euros','O emissor: ______________________':'Emisor: ______________________','O cliente: ______________________':'Cliente: ______________________','Sem IVA:':'Sin IVA:','IVA:':'IVA:','Total:':'Total:','carga':'carga','carga ':'carga ','à saída do 1.º andar':'a la salida de la etapa 1','no efluente tratado':'en el efluente tratado','Superfície segundo':'Área según','INSUFICIENTE':'INSUFICIENTE','ORCAMENTO':'PRESUPUESTO',
'Indique um nome e adicione pelo menos uma linha.':'Introduzca un nombre y añada al menos una partida.','Já existe um orçamento com este nome. Clique em Guardar outra vez para o substituir.':'Ya existe un presupuesto con este nombre. Pulse Guardar de nuevo para sustituirlo.','Orçamento guardado.':'Presupuesto guardado.','Não foi possível guardar. Use Exportar ficheiro.':'No se pudo guardar. Use Exportar archivo.','Não foi possível ler os orçamentos guardados.':'No se pudieron leer los presupuestos guardados.','Não foi possível abrir.':'No se pudo abrir el presupuesto.','Clique em Eliminar outra vez para apagar':'Pulse Eliminar de nuevo para borrar','Não foi possível eliminar.':'No se pudo eliminar el presupuesto.','Escolha uma atividade ou escreva outra.':'Elija una actividad o escriba otra.','Orçamento aberto.':'Presupuesto abierto.','Orçamento eliminado.':'Presupuesto eliminado.','Ficheiro inválido.':'Archivo no válido.','Ficheiro importado. Clique em Guardar para o manter.':'Archivo importado. Pulse Guardar para conservarlo.',
'Estaleiro, desmatação, decapagem e drenagem do terreno':'Instalación, desbroce, retirada de tierra vegetal y drenaje','Terraplenagem em massa':'Movimiento de tierras en masa','Escavação de valas para tubagens':'Excavación de zanjas para tuberías','Evacuação de terras sobrantes':'Retirada de tierras sobrantes','Caminho de acesso e áreas de circulação':'Camino de acceso y zonas de circulación','Tubagem PVC DN63, fornecimento e assentamento':'Tubería PVC DN63, suministro e instalación','Tubagem PVC DN125, fornecimento e assentamento':'Tubería PVC DN125, suministro e instalación','Caixas de distribuição, recolha, visita e sifonagem':'Cámaras de distribución, recogida, inspección y sifón','Canal de gradagem, dégrilleur e medidor Venturi':'Canal de rejas, reja y medidor Venturi','Geomembrana PEAD 1,5 mm com geotêxtil':'Geomembrana PEAD de 1,5 mm con geotextil','Material drenante 2/8, 0,50 m':'Material drenante 2/8, 0,50 m','Material drenante 3/20, 0,15 m':'Material de transición 3/20, 0,15 m','Material drenante 20/60, 0,25 m':'Material drenante 20/60, 0,25 m','Argila, espalhamento e compactação':'Arcilla, extendido y compactación','Distribuição em inox DN40 e DN32':'Distribución de acero inoxidable DN40 y DN32','Placas anti-escavação em betão':'Placas de hormigón antiexcavación','Drenos PEAD DN110 e DN125':'Drenes PEAD DN110 y DN125','Tubos de ventilação DN100 e DN65':'Tubos de ventilación DN100 y DN65','Chapéus de ventilação em inox':'Sombreretes de ventilación de acero inoxidable','Areia siliciosa de aluvião, 0,30 m':'Arena silícea aluvial, 0,30 m','Material drenante 5/10, 0,15 m':'Material de transición 5/10, 0,15 m','Material drenante 20/40, 0,25 m':'Material drenante 20/40, 0,25 m','Distribuição em inox DN50 e DN32':'Distribución de acero inoxidable DN50 y DN32','Suportes em inox para tubos de repartição':'Soportes de acero inoxidable para tuberías de distribución','Descarregador (trop-plein) em betão armado':'Aliviadero de hormigón armado','Canal Venturi':'Canal Venturi','Sifão auto-ferrante':'Sifón autocebante','Arrelvamento de taludes e envolvente':'Plantación de césped en taludes y alrededores','Plantação (macrófitas)':'Plantación (macrófitas)','Válvula antirretorno DN63':'Válvula antirretorno DN63','Vedação e portão':'Cercado y puerta','Tampas, arranjos exteriores e diversos':'Tapas, obras exteriores y varios',
'DCO':'DQO','DBO5':'DBO₅','MES':'SST','NTK':'NTK','Superfície segundo DCO':'Área según DQO','Superfície segundo DBO5':'Área según DBO₅','Superfície segundo MES':'Área según SST','Superfície segundo NTK':'Área según NTK'
}
};
Object.assign(traducoesExtras.en,{'Outra (escrever ao lado)':'Other (enter below)','Calcular':'Calculate','todos os valores devem ser positivos':'all values must be positive'});
Object.assign(traducoesExtras.fr,{'Outra (escrever ao lado)':'Autre (saisir ci-dessous)','Calcular':'Calculer','todos os valores devem ser positivos':'toutes les valeurs doivent être positives'});
Object.assign(traducoesExtras.es,{'Outra (escrever ao lado)':'Otra (escribir abajo)','Calcular':'Calcular','todos os valores devem ser positivos':'todos deben ser valores positivos'});
Object.assign(traducoesExtras.en,{
'Número de tubos':'Number of pipes','Caudal por tubo':'Flow per pipe','Diâmetro calculado':'Calculated diameter','Diâmetro normalizado':'Standardized diameter','Secção plena':'Full-flow area','Velocidade a secção plena':'Full-flow velocity','Caudal a secção plena':'Full-flow rate','Velocidade de escoamento':'Flow velocity','Altura de água':'Water depth','Caudal de ponta da rede (m³/s)':'Network peak flow (m³/s)','Lado do compartimento':'Cell side','Volume por compartimento':'Volume per cell','Tempo de retenção (camada saturada de 0,50 m)':'Retention time (0.50 m saturated layer)','valores positivos':'positive values','Outras atividades':'Other activities','plantas':'plants','dias':'days','EH':'PE',', a lista detalhada traz a unidade e o preço de referência.':', the itemized list includes units and reference prices.'
});
Object.assign(traducoesExtras.fr,{
'Número de tubos':'Nombre de conduites','Caudal por tubo':'Débit par conduite','Diâmetro calculado':'Diamètre calculé','Diâmetro normalizado':'Diamètre normalisé','Secção plena':'Section pleine','Velocidade a secção plena':'Vitesse en section pleine','Caudal a secção plena':'Débit en section pleine','Velocidade de escoamento':'Vitesse d’écoulement','Altura de água':'Tirant d’eau','Caudal de ponta da rede (m³/s)':'Débit de pointe du réseau (m³/s)','Lado do compartimento':'Côté du compartiment','Volume por compartimento':'Volume par compartiment','Tempo de retenção (camada saturada de 0,50 m)':'Temps de séjour (couche saturée de 0,50 m)','valores positivos':'valeurs positives','Outras atividades':'Autres activités','plantas':'plantes','dias':'jours',', a lista detalhada traz a unidade e o preço de referência.':', la liste détaillée indique l’unité et le prix de référence.'
});
Object.assign(traducoesExtras.es,{
'Número de tubos':'Número de tuberías','Caudal por tubo':'Caudal por tubería','Diâmetro calculado':'Diámetro calculado','Diâmetro normalizado':'Diámetro normalizado','Secção plena':'Sección llena','Velocidade a secção plena':'Velocidad a sección llena','Caudal a secção plena':'Caudal a sección llena','Velocidade de escoamento':'Velocidad de circulación','Altura de água':'Altura de agua','Caudal de ponta da rede (m³/s)':'Caudal punta de la red (m³/s)','Lado do compartimento':'Lado de la celda','Volume por compartimento':'Volumen por celda','Tempo de retenção (camada saturada de 0,50 m)':'Tiempo de retención (capa saturada de 0,50 m)','valores positivos':'valores positivos','Outras atividades':'Otras actividades','plantas':'plantas','dias':'días',', a lista detalhada traz a unidade e o preço de referência.':', la lista detallada indica la unidad y el precio de referencia.'
});
Object.assign(traducoesExtras.en,{'Lâmina de água (m)':'Water depth (m)','NTK (g/EH/d)':'TKN (g/PE/d)','IVA':'VAT'});
Object.assign(traducoesExtras.fr,{'Lâmina de água (m)':'Lame d’eau (m)','NTK (g/EH/d)':'NTK (g/EH/j)','IVA':'TVA'});
Object.assign(traducoesExtras.es,{'Lâmina de água (m)':'Altura de agua (m)','NTK (g/EH/d)':'NTK (g/HE/d)','IVA':'IVA'});
Object.assign(traducoesExtras.en,{
'Aplicação modular':'Modular application','Abra cada componente numa página própria. Os dados necessários para a segunda etapa são partilhados entre páginas neste navegador.':'Open each component on its own page. Data needed for the second stage is shared between pages in this browser.','Escolher módulo':'Choose a module','Filtro vertical · 1.º andar medido':'Vertical filter · stage 1 (measured)','Filtro vertical · 2.º andar medido':'Vertical filter · stage 2 (measured)','Filtro horizontal · medido':'Horizontal filter (measured)','Filtro vertical · 1.º andar não medido':'Vertical filter · stage 1 (estimated)','Filtro vertical · 2.º andar não medido':'Vertical filter · stage 2 (estimated)','Filtro horizontal · não medido':'Horizontal filter (estimated)','Dimensione a grelha manual de entrada do sistema.':'Size the system inlet manual screen.','Dimensione o primeiro andar com dados medidos de qualidade do efluente.':'Size the first stage using measured effluent quality data.','O cálculo usa os dados guardados na página do primeiro andar medido.':'This calculation uses data saved on the measured first-stage page.','Dimensione os compartimentos horizontais com os dados medidos do efluente.':'Size the horizontal cells using measured effluent data.','Informe população, caudal e cargas por habitante adotadas no projeto.':'Enter the population, flow and per-capita loads assumed for the design.','O cálculo usa os dados guardados na página do primeiro andar não medido.':'This calculation uses data saved on the estimated first-stage page.','Dimensione o filtro horizontal com as cargas por habitante definidas para o projeto.':'Size the horizontal filter using the per-capita loads set for the design.','Calcule o diâmetro, o caudal e as condições de escoamento das tubagens.':'Calculate pipe diameter, flow and flow conditions.','Calcule o volume geométrico da caixa de chegada.':'Calculate the inlet chamber geometric volume.','Calcule o volume geométrico da caixa de repartição.':'Calculate the distribution chamber geometric volume.','Calcule o volume geométrico da vala de infiltração.':'Calculate the infiltration trench geometric volume.','Este cálculo usa os dados guardados da etapa anterior: ':'This calculation uses data saved from the previous stage: ','Calcule primeiro a etapa anterior nesta aplicação.':'Calculate the previous stage first in this application.','Dados incompletos':'Incomplete data','Não foi possível ler os dados da etapa anterior.':'Could not read the previous stage data.'
});
Object.assign(traducoesExtras.fr,{
'Aplicação modular':'Application modulaire','Abra cada componente numa página própria. Os dados necessários para a segunda etapa são partilhados entre páginas neste navegador.':'Ouvrez chaque composant sur sa propre page. Les données nécessaires à la deuxième étape sont partagées entre les pages de ce navigateur.','Escolher módulo':'Choisir un module','Filtro vertical · 1.º andar medido':'Filtre vertical · 1er étage (mesuré)','Filtro vertical · 2.º andar medido':'Filtre vertical · 2e étage (mesuré)','Filtro horizontal · medido':'Filtre horizontal (mesuré)','Filtro vertical · 1.º andar não medido':'Filtre vertical · 1er étage (estimé)','Filtro vertical · 2.º andar não medido':'Filtre vertical · 2e étage (estimé)','Filtro horizontal · não medido':'Filtre horizontal (estimé)','Dimensione a grelha manual de entrada do sistema.':'Dimensionnez la grille manuelle à l’entrée du système.','Dimensione o primeiro andar com dados medidos de qualidade do efluente.':'Dimensionnez le premier étage à partir des mesures de qualité de l’effluent.','O cálculo usa os dados guardados na página do primeiro andar medido.':'Ce calcul utilise les données enregistrées sur la page du premier étage mesuré.','Dimensione os compartimentos horizontais com os dados medidos do efluente.':'Dimensionnez les compartiments horizontaux à partir des mesures de l’effluent.','Informe população, caudal e cargas por habitante adotadas no projeto.':'Saisissez la population, le débit et les charges par habitant retenus pour le projet.','O cálculo usa os dados guardados na página do primeiro andar não medido.':'Ce calcul utilise les données enregistrées sur la page du premier étage estimé.','Dimensione o filtro horizontal com as cargas por habitante definidas para o projeto.':'Dimensionnez le filtre horizontal à partir des charges par habitant définies pour le projet.','Calcule o diâmetro, o caudal e as condições de escoamento das tubagens.':'Calculez le diamètre, le débit et les conditions d’écoulement des canalisations.','Calcule o volume geométrico da caixa de chegada.':'Calculez le volume géométrique du regard d’arrivée.','Calcule o volume geométrico da caixa de repartição.':'Calculez le volume géométrique du regard de répartition.','Calcule o volume geométrico da vala de infiltração.':'Calculez le volume géométrique de la noue d’infiltration.','Este cálculo usa os dados guardados da etapa anterior: ':'Ce calcul utilise les données enregistrées à l’étape précédente : ','Calcule primeiro a etapa anterior nesta aplicação.':'Calculez d’abord l’étape précédente dans cette application.','Dados incompletos':'Données incomplètes','Não foi possível ler os dados da etapa anterior.':'Impossible de lire les données de l’étape précédente.'
});
Object.assign(traducoesExtras.es,{
'Aplicação modular':'Aplicación modular','Abra cada componente numa página própria. Os dados necessários para a segunda etapa são partilhados entre páginas neste navegador.':'Abra cada componente en su propia página. Los datos necesarios para la segunda etapa se comparten entre páginas en este navegador.','Escolher módulo':'Elegir módulo','Filtro vertical · 1.º andar medido':'Filtro vertical · etapa 1 (medido)','Filtro vertical · 2.º andar medido':'Filtro vertical · etapa 2 (medido)','Filtro horizontal · medido':'Filtro horizontal (medido)','Filtro vertical · 1.º andar não medido':'Filtro vertical · etapa 1 (estimado)','Filtro vertical · 2.º andar não medido':'Filtro vertical · etapa 2 (estimado)','Filtro horizontal · não medido':'Filtro horizontal (estimado)','Dimensione a grelha manual de entrada do sistema.':'Dimensione la reja manual de entrada del sistema.','Dimensione o primeiro andar com dados medidos de qualidade do efluente.':'Dimensione la primera etapa con datos medidos de calidad del efluente.','O cálculo usa os dados guardados na página do primeiro andar medido.':'Este cálculo utiliza los datos guardados en la página de la primera etapa medida.','Dimensione os compartimentos horizontais com os dados medidos do efluente.':'Dimensione los compartimentos horizontales con los datos medidos del efluente.','Informe população, caudal e cargas por habitante adotadas no projeto.':'Indique la población, el caudal y las cargas por habitante utilizadas en el proyecto.','O cálculo usa os dados guardados na página do primeiro andar não medido.':'Este cálculo utiliza los datos guardados en la página de la primera etapa estimada.','Dimensione o filtro horizontal com as cargas por habitante definidas para o projeto.':'Dimensione el filtro horizontal con las cargas por habitante definidas para el proyecto.','Calcule o diâmetro, o caudal e as condições de escoamento das tubagens.':'Calcule el diámetro, el caudal y las condiciones de flujo de las tuberías.','Calcule o volume geométrico da caixa de chegada.':'Calcule el volumen geométrico de la cámara de llegada.','Calcule o volume geométrico da caixa de repartição.':'Calcule el volumen geométrico de la cámara de distribución.','Calcule o volume geométrico da vala de infiltração.':'Calcule el volumen geométrico de la zanja de infiltración.','Este cálculo usa os dados guardados da etapa anterior: ':'Este cálculo utiliza los datos guardados de la etapa anterior: ','Calcule primeiro a etapa anterior nesta aplicação.':'Calcule primero la etapa anterior en esta aplicación.','Dados incompletos':'Datos incompletos','Não foi possível ler os dados da etapa anterior.':'No se pudieron leer los datos de la etapa anterior.'
});
Object.assign(traducoesExtras.en,{
'Orçamento':'Estimate','Módulos de cálculo':'Sizing modules','Uma ferramenta prática para dimensionar filtros verticais, horizontais, tubagens e componentes do tratamento, com valores iniciais fundamentados na tese de 2021.':'A practical tool for sizing vertical and horizontal filters, pipes and treatment components, with initial values based on the 2021 thesis.','Dimensionamento da grelha manual de entrada.':'Manual inlet screen sizing.','Dimensionamento com dados medidos de qualidade do efluente.':'Sizing using measured effluent quality data.','Dimensionamento com cargas por habitante.':'Sizing using per-capita loads.','Segunda etapa baseada nos dados não medidos.':'Second stage based on estimated data.','Dimensionamento por cargas de projeto.':'Sizing based on design loads.','Volume geométrico da caixa.':'Chamber geometric volume.','Volume geométrico da vala.':'Trench geometric volume.','Estimativa de custos e gestão de orçamentos guardados.':'Cost estimate and saved-estimate management.','Dados da etapa anterior não guardados':'Previous-stage data was not saved.','Verifique as permissões de armazenamento do navegador.':'Check your browser storage permissions.'
});
Object.assign(traducoesExtras.fr,{
'Orçamento':'Devis','Módulos de cálculo':'Modules de dimensionnement','Uma ferramenta prática para dimensionar filtros verticais, horizontais, tubagens e componentes do tratamento, com valores iniciais fundamentados na tese de 2021.':'Un outil pratique pour dimensionner les filtres verticaux et horizontaux, les canalisations et les ouvrages annexes, avec des valeurs initiales issues de la thèse de 2021.','Dimensionamento da grelha manual de entrada.':'Dimensionnement de la grille manuelle d’entrée.','Dimensionamento com dados medidos de qualidade do efluente.':'Dimensionnement à partir des mesures de qualité de l’effluent.','Dimensionamento com cargas por habitante.':'Dimensionnement à partir des charges par habitant.','Segunda etapa baseada nos dados não medidos.':'Deuxième étape basée sur les données estimées.','Dimensionamento por cargas de projeto.':'Dimensionnement à partir des charges de conception.','Volume geométrico da caixa.':'Volume géométrique du regard.','Volume geométrico da vala.':'Volume géométrique de la noue.','Estimativa de custos e gestão de orçamentos guardados.':'Estimation des coûts et gestion des devis enregistrés.','Dados da etapa anterior não guardados':'Les données de l’étape précédente n’ont pas été enregistrées.','Verifique as permissões de armazenamento do navegador.':'Vérifiez les autorisations de stockage du navigateur.'
});
Object.assign(traducoesExtras.es,{
'Orçamento':'Presupuesto','Módulos de cálculo':'Módulos de dimensionamiento','Uma ferramenta prática para dimensionar filtros verticais, horizontais, tubagens e componentes do tratamento, com valores iniciais fundamentados na tese de 2021.':'Una herramienta práctica para dimensionar filtros verticales y horizontales, tuberías y componentes de tratamiento, con valores iniciales basados en la tesis de 2021.','Dimensionamento da grelha manual de entrada.':'Dimensionamiento de la reja manual de entrada.','Dimensionamento com dados medidos de qualidade do efluente.':'Dimensionamiento con datos medidos de calidad del efluente.','Dimensionamento com cargas por habitante.':'Dimensionamiento con cargas por habitante.','Segunda etapa baseada nos dados não medidos.':'Segunda etapa basada en datos estimados.','Dimensionamento por cargas de projeto.':'Dimensionamiento con cargas de diseño.','Volume geométrico da caixa.':'Volumen geométrico de la cámara.','Volume geométrico da vala.':'Volumen geométrico de la zanja.','Estimativa de custos e gestão de orçamentos guardados.':'Estimación de costes y gestión de presupuestos guardados.','Dados da etapa anterior não guardados':'No se guardaron los datos de la etapa anterior.','Verifique as permissões de armazenamento do navegador.':'Compruebe los permisos de almacenamiento del navegador.'
});
Object.assign(traducoesExtras.en,{'Dimensionamento de filtros plantados':'Constructed wetland sizing','Logótipo do Instituto Politécnico':'Polytechnic Institute logo','Logótipo da Universidade Kimpa Vita (UNIKIVI)':'Kimpa Vita University (UNIKIVI) logo'});
Object.assign(traducoesExtras.fr,{'Dimensionamento de filtros plantados':'Dimensionnement des filtres plantés','Logótipo do Instituto Politécnico':'Logo de l’Institut polytechnique','Logótipo da Universidade Kimpa Vita (UNIKIVI)':'Logo de l’Université Kimpa Vita (UNIKIVI)'});
Object.assign(traducoesExtras.es,{'Dimensionamento de filtros plantados':'Dimensionamiento de filtros plantados','Logótipo do Instituto Politécnico':'Logotipo del Instituto Politécnico','Logótipo da Universidade Kimpa Vita (UNIKIVI)':'Logotipo de la Universidad Kimpa Vita (UNIKIVI)'});
Object.assign(traducoesExtras.en,{
'UNIVERSIDADE KIMPA VITA':'KIMPA VITA UNIVERSITY','Ciência · Inovação · Desenvolvimento':'Science · Innovation · Development','Ferramentas para a Engenharia Hidráulica e Saneamento das Águas':'Tools for Hydraulic Engineering and Water Sanitation','Ferramenta de cálculo e dimensionamento de filtros plantados com macrófitas para o tratamento de águas residuais em meio rural':'Calculation and design tool for macrophyte-planted filters for rural wastewater treatment','Solução sustentável para um ambiente mais saudável':'A sustainable solution for a healthier environment','Iniciar Cálculo':'Start Sizing','Tecnologia Verde':'Green Technology','Gestão Sustentável da Água':'Sustainable Water Management','Desenvolvimento Rural':'Rural Development','Um Futuro Melhor':'A Better Future','Áreas de impacto':'Areas of impact','Os valores de projeto devem ser validados por profissional habilitado antes da construção.':'Design values must be validated by a qualified professional before construction.'
});
Object.assign(traducoesExtras.fr,{
'UNIVERSIDADE KIMPA VITA':'UNIVERSITÉ KIMPA VITA','Ciência · Inovação · Desenvolvimento':'Science · Innovation · Développement','Ferramentas para a Engenharia Hidráulica e Saneamento das Águas':'Outils pour le génie hydraulique et l’assainissement de l’eau','Ferramenta de cálculo e dimensionamento de filtros plantados com macrófitas para o tratamento de águas residuais em meio rural':'Outil de calcul et de dimensionnement des filtres plantés à macrophytes pour le traitement des eaux usées en milieu rural','Solução sustentável para um ambiente mais saudável':'Une solution durable pour un environnement plus sain','Iniciar Cálculo':'Commencer le calcul','Tecnologia Verde':'Technologie verte','Gestão Sustentável da Água':'Gestion durable de l’eau','Desenvolvimento Rural':'Développement rural','Um Futuro Melhor':'Un avenir meilleur','Áreas de impacto':'Domaines d’impact','Os valores de projeto devem ser validados por profissional habilitado antes da construção.':'Les valeurs de conception doivent être vérifiées par un professionnel qualifié avant la construction.'
});
Object.assign(traducoesExtras.es,{
'UNIVERSIDADE KIMPA VITA':'UNIVERSIDAD KIMPA VITA','Ciência · Inovação · Desenvolvimento':'Ciencia · Innovación · Desarrollo','Ferramentas para a Engenharia Hidráulica e Saneamento das Águas':'Herramientas para ingeniería hidráulica y saneamiento del agua','Ferramenta de cálculo e dimensionamento de filtros plantados com macrófitas para o tratamento de águas residuais em meio rural':'Herramienta de cálculo y diseño de filtros plantados con macrófitas para el tratamiento de aguas residuales en zonas rurales','Solução sustentável para um ambiente mais saudável':'Una solución sostenible para un entorno más saludable','Iniciar Cálculo':'Iniciar cálculo','Tecnologia Verde':'Tecnología verde','Gestão Sustentável da Água':'Gestión sostenible del agua','Desenvolvimento Rural':'Desarrollo rural','Um Futuro Melhor':'Un futuro mejor','Áreas de impacto':'Áreas de impacto','Os valores de projeto devem ser validados por profissional habilitado antes da construção.':'Los valores de diseño deben ser validados por un profesional cualificado antes de la construcción.'
});
Object.assign(traducoesExtras.en,{
'Ciência • Inovação • Desenvolvimento':'Science • Innovation • Development','Navegação principal':'Main navigation','Início':'Home','Sobre o SystemEHeSA':'About SystemEHeSA','Ferramentas':'Tools','Fundamentação':'Background','Resultados':'Results','Relatórios':'Reports','Contactos':'Contact','Abrir menu':'Open menu','Fechar menu':'Close menu','Menu':'Menu','Ferramentas para apoiar o dimensionamento de filtros plantados com macrófitas e componentes associados ao tratamento de águas residuais em meio rural.':'Tools to support the sizing of macrophyte-planted filters and related components for rural wastewater treatment.','Resultados de cálculo':'Calculation results','Preencha os dados do módulo e selecione':'Enter the module data and select','para consultar os resultados. Os valores podem ser impressos ou guardados em PDF.':'to view the results. Values can be printed or saved as PDF.','Explorar ferramentas':'Explore tools','Relatórios e orçamento':'Reports and estimate','Imprima os resultados de dimensionamento a partir de cada módulo ou prepare uma estimativa de custos na área de orçamento.':'Print sizing results from each module, or prepare a cost estimate in the estimate area.','Abrir orçamento':'Open estimate','Fundamentação e macrófitas':'Background and macrophytes','Espécies vegetais de referência utilizadas em filtros plantados para tratamento de efluentes.':'Reference plant species used in planted filters for wastewater treatment.','Emblema ecológico de água e energia do SystemEHeSA':'SystemEHeSA water and energy ecological emblem'
});
Object.assign(traducoesExtras.fr,{
'Ciência • Inovação • Desenvolvimento':'Science • Innovation • Développement','Navegação principal':'Navigation principale','Início':'Accueil','Sobre o SystemEHeSA':'À propos de SystemEHeSA','Ferramentas':'Outils','Fundamentação':'Fondements','Resultados':'Résultats','Relatórios':'Rapports','Contactos':'Contacts','Abrir menu':'Ouvrir le menu','Fechar menu':'Fermer le menu','Menu':'Menu','Ferramentas para apoiar o dimensionamento de filtros plantados com macrófitas e componentes associados ao tratamento de águas residuais em meio rural.':'Outils pour aider au dimensionnement des filtres plantés à macrophytes et des ouvrages associés au traitement des eaux usées en milieu rural.','Resultados de cálculo':'Résultats de calcul','Preencha os dados do módulo e selecione':'Saisissez les données du module et sélectionnez','para consultar os resultados. Os valores podem ser impressos ou guardados em PDF.':'pour consulter les résultats. Les valeurs peuvent être imprimées ou enregistrées en PDF.','Explorar ferramentas':'Découvrir les outils','Relatórios e orçamento':'Rapports et devis','Imprima os resultados de dimensionamento a partir de cada módulo ou prepare uma estimativa de custos na área de orçamento.':'Imprimez les résultats de dimensionnement de chaque module ou préparez une estimation des coûts dans la section des devis.','Abrir orçamento':'Ouvrir les devis','Fundamentação e macrófitas':'Fondements et macrophytes','Espécies vegetais de referência utilizadas em filtros plantados para tratamento de efluentes.':'Espèces végétales de référence utilisées dans les filtres plantés pour le traitement des effluents.','Emblema ecológico de água e energia do SystemEHeSA':'Emblème écologique d’eau et d’énergie de SystemEHeSA'
});
Object.assign(traducoesExtras.es,{
'Ciência • Inovação • Desenvolvimento':'Ciencia • Innovación • Desarrollo','Navegação principal':'Navegación principal','Início':'Inicio','Sobre o SystemEHeSA':'Sobre SystemEHeSA','Ferramentas':'Herramientas','Fundamentação':'Fundamentos','Resultados':'Resultados','Relatórios':'Informes','Contactos':'Contacto','Abrir menu':'Abrir menú','Fechar menu':'Cerrar menú','Menu':'Menú','Ferramentas para apoiar o dimensionamento de filtros plantados com macrófitas e componentes associados ao tratamento de águas residuais em meio rural.':'Herramientas para apoyar el diseño de filtros plantados con macrófitas y componentes relacionados para el tratamiento de aguas residuales rurales.','Resultados de cálculo':'Resultados de cálculo','Preencha os dados do módulo e selecione':'Introduzca los datos del módulo y seleccione','para consultar os resultados. Os valores podem ser impressos ou guardados em PDF.':'para consultar los resultados. Los valores se pueden imprimir o guardar en PDF.','Explorar ferramentas':'Explorar herramientas','Relatórios e orçamento':'Informes y presupuesto','Imprima os resultados de dimensionamento a partir de cada módulo ou prepare uma estimativa de custos na área de orçamento.':'Imprima los resultados de dimensionamiento de cada módulo o prepare una estimación de costes en la sección de presupuesto.','Abrir orçamento':'Abrir presupuesto','Fundamentação e macrófitas':'Fundamentos y macrófitas','Espécies vegetais de referência utilizadas em filtros plantados para tratamento de efluentes.':'Especies vegetales de referencia utilizadas en filtros plantados para tratar efluentes.','Emblema ecológico de água e energia do SystemEHeSA':'Emblema ecológico de agua y energía de SystemEHeSA'
});
Object.assign(traducoes.en,traducoesExtras.en);
Object.assign(traducoes.fr,traducoesExtras.fr);
Object.assign(traducoes.es,traducoesExtras.es);
const numeroLocale=preferencias.find(x=>x.toLowerCase().startsWith(idioma))||idioma;
document.documentElement.lang=numeroLocale;
const T=texto=>{
 const dic=traducoes[idioma]||{};
 if(dic[texto])return dic[texto];
 const prefixo='Superfície segundo ';
 if(texto.startsWith(prefixo))return `${T('Superfície segundo')} ${T(texto.slice(prefixo.length))}`;
 for(const sufixo of [' à saída do 1.º andar',' no efluente tratado']){
  if(texto.endsWith(sufixo))return `${T(texto.slice(0,-sufixo.length))} ${T(sufixo.trim())}`;
 }
 return texto.replace(/\b(DCO|DBO5|MES|NTK)\b/g,termo=>dic[termo]||termo)
  .replace(' (INSUFICIENTE)',` (${dic.INSUFICIENTE||'INSUFICIENTE'})`)
  .replace(/\bplantas\b/gi,dic.plantas||'plantas')
  .replace(/\bdias\b/gi,dic.dias||'dias')
  .replace(/\bEH\b/g,dic.EH||'EH')
  .replace(/\bcarga\b/gi,dic.carga||'carga');
};
function aplicarIdioma(raiz=document.body){
 const dic=traducoes[idioma]||{},walker=document.createTreeWalker(raiz,NodeFilter.SHOW_TEXT);
 let no;while(no=walker.nextNode()){
  if(no.parentElement&&['SCRIPT','STYLE'].includes(no.parentElement.tagName))continue;
  const original=no.nodeValue.trim(),traduzido=dic[original];
  if(traduzido&&traduzido!==original)no.nodeValue=no.nodeValue.replace(original,traduzido);
 }
 raiz.querySelectorAll?.('[aria-label],[title],[alt]').forEach(el=>{
  for(const a of ['aria-label','title','alt'])if(el.hasAttribute(a)&&dic[el.getAttribute(a)])el.setAttribute(a,dic[el.getAttribute(a)]);
 });
}
function inicializarNavegacaoHome(){
 const botao=document.getElementById('home-nav-toggle'),menu=document.getElementById('home-navigation');
 if(!botao||!menu)return;
 const consultaMovel=matchMedia('(max-width: 1180px)');
 const atualizarEstado=()=>{
  const movel=consultaMovel.matches,aberto=botao.getAttribute('aria-expanded')==='true';
  if(!movel)botao.setAttribute('aria-expanded','false');
  menu.hidden=movel&&!aberto;
  botao.setAttribute('aria-label',T(movel&&aberto?'Fechar menu':'Abrir menu'));
 };
 const atualizarAtivo=()=>{
  const hash=location.hash||'#inicio';
  menu.querySelectorAll('a[href^="#"]').forEach(link=>{
   if(link.getAttribute('href')===hash)link.setAttribute('aria-current','page');
   else link.removeAttribute('aria-current');
  });
 };
 botao.addEventListener('click',()=>{
  if(!consultaMovel.matches)return;
  botao.setAttribute('aria-expanded',botao.getAttribute('aria-expanded')!=='true');
  atualizarEstado();
 });
 menu.addEventListener('click',evento=>{
  if(consultaMovel.matches&&evento.target instanceof Element&&evento.target.closest('a')){
   botao.setAttribute('aria-expanded','false');
   atualizarEstado();
  }
 });
 if(consultaMovel.addEventListener)consultaMovel.addEventListener('change',atualizarEstado);
 else consultaMovel.addListener(atualizarEstado);
 addEventListener('hashchange',atualizarAtivo);
 atualizarEstado();
 atualizarAtivo();
}
function adicionarMarcaInstitucional(){
 const cabecalho=document.querySelector('main > header');
 if(!cabecalho||cabecalho.querySelector('.brandbar'))return;
 const prefixo=document.body.dataset.modulePage?'../':'';
 const barra=document.createElement('div'),marcaCentral=document.createElement('div'),universidade=document.createElement('strong'),lema=document.createElement('span'),produto=document.createElement('strong'),descricao=document.createElement('span');
 const logoIP=document.createElement('img'),logoUNIKIVI=document.createElement('img');
 barra.className='brandbar';marcaCentral.className='brand-center';
 logoIP.className=logoUNIKIVI.className='brand-logo';
 logoIP.src=`${prefixo}LogoIP.jpg`;logoIP.alt=T('Logótipo do Instituto Politécnico');
 logoUNIKIVI.src=`${prefixo}images.jpg`;logoUNIKIVI.alt=T('Logótipo da Universidade Kimpa Vita (UNIKIVI)');
 universidade.textContent=T('UNIVERSIDADE KIMPA VITA');lema.textContent=T('Ciência · Inovação · Desenvolvimento');
 produto.textContent='SystemEHeSA';descricao.textContent=T('Ferramentas para a Engenharia Hidráulica e Saneamento das Águas');
 produto.className='brand-product';descricao.className='brand-description';
 marcaCentral.append(universidade,lema,produto,descricao);barra.append(logoIP,marcaCentral,logoUNIKIVI);cabecalho.prepend(barra);
}
const observadorIdioma=new MutationObserver(()=>aplicarIdioma());
observadorIdioma.observe(document.querySelector('main'),{childList:true,subtree:true,characterData:true});
function degrilleur(x){
 const O=x.e/(x.e+x.d), S=x.Q/(x.v*O*x.C), a=x.ang*Math.PI/180, L=x.t/Math.sin(a);
 const dh=x.beta*Math.pow(x.d/x.e,4/3)*x.v*x.v/(2*9.81)*Math.sin(a);
 return {O,S,L,l:S/L,dh,H:dh+2*x.t+0.5};
}
function filtro(x){
 const M={DCO:x.DCO*x.Q,DBO5:x.DBO*x.Q,MES:x.MES*x.Q,NTK:x.NTK*x.Q};
 const ref=x.ref==1?{DCO:300,DBO5:120,MES:140,NTK:30}:{DCO:350,DBO5:150,MES:150,NTK:30};
 const S={};for(const k in M)S[k]=M[k]/ref[k];S.HLR=x.Q/0.37;
 const lim=Object.keys(S).reduce((a,b)=>S[b]>S[a]?b:a), Su=S[lim];
 let c=Math.ceil(Math.sqrt(Su)*10)/10;
 while(3*c*c/x.P<1.2)c=Math.round((c+0.1)*10)/10;
 const A=c*c, V=A*x.lame, Qal=A*0.5;
 return {M,S,lim,Su,c,A,At:3*A,EH:3*A/x.P,V,Qal,N:x.Q/V,q:Qal/60,T:V/(Qal/60),roseaux:4*3*A};
}
const campos={
 h:[['P','População (EH)',450],['Q','Caudal médio diário (m³/d)',46],['DBOeh','CBO₅ bruta (g/EH/d)',33.3],['Co','Concentração a atingir (mg/L)',30],['C0','Concentração de fundo C* (mg/L)',7],['kA','kA (m/ano)',32],['esteiras','Número P (P-k-C*)',3],['poro','Porosidade',0.35],['comp','Comprimento do compartimento (m)',38],['larg','Largura do compartimento (m)',21]],
 t:[['Qp','Caudal de ponta da rede (m³/s)',0.00153],['i','Declive (m/m)',0.02],['man','Coeficiente de Manning n',0.014],['K','Rugosidade K (Strickler)',70]],
 d:[['Q','Caudal de ponta (m³/s)',0.00153],['v','Velocidade (m/s)',0.6],['d','Espessura das barras (mm)',10],['e','Espaço entre barras (mm)',30],['C','Coeficiente de colmatagem',0.3],['t','Altura de água (m)',0.1],['beta','Coeficiente de forma β',1.79],['ang','Inclinação (graus)',60]],
 f:[['P','População (EH)',450],['Q','Caudal médio diário (m³/d)',46],['DCO','CQO / DCO (mg/L)',535],['DBO','CBO₅ / DBO₅ (mg/L)',326],['MES','SST / MES (mg/L)',362],['NTK','NTK (mg/L)',70],['lame','Lâmina de água por descarga (m)',0.03]]};
const n=(v,c=2)=>Number.isFinite(v)?v.toLocaleString(numeroLocale,{maximumFractionDigits:c}):'—';
const linhas=r=>r.map(([a,b])=>`<tr><td>${T(String(a))}</td><td><b>${T(String(b))}</b></td></tr>`).join('');
function atualizarResumo(items){
 const alvo=document.getElementById('dashboard-resumo');
 if(alvo)alvo.innerHTML=items.map(([k,v])=>`<dt>${T(String(k))}</dt><dd>${T(String(v))}</dd>`).join('');
}
function filtro2(x){
 const um=filtro(x),Su1=um.Su,rec={DCO:300,DBO5:120,MES:140,NTK:30},tx={DCO:.8,DBO5:.9,MES:.9};
 const M={};for(const k in tx)M[k]=rec[k]*Su1*(1-tx[k]);
 M.NTK=(30-1.1128*30**0.8126)*Su1;
 const lim2={DCO:70,DBO5:20,MES:30,NTK:15},S={};for(const k in M)S[k]=M[k]/lim2[k];S.HLR=x.Q/0.37;
 const lim=Object.keys(S).reduce((p,q)=>S[q]>S[p]?q:p),Su=S[lim];
 const c=Math.max(um.c,Math.ceil(Math.sqrt(Su)*10)/10);
 const out={DCO:M.DCO*.25,DBO5:M.DBO5*.2,MES:M.MES*.2,NTK:(15-1.194*15**0.8622)*S.NTK};
 return {M,S,lim,Su,c,A:c*c,At:2*c*c,EH:2*c*c/x.P,out,roseaux:4*2*c*c};
}
function horizontal(x){
 const Ci=x.DBOeh*x.P/x.Q/3;
 if(!(x.Co>x.C0&&Ci>x.Co))return null;
 const St=x.esteiras*x.Q*365/x.kA*(((Ci-x.C0)/(x.Co-x.C0))**(1/x.esteiras)-1);
 const auto=x.modo!=2;
 const larg=auto?Math.ceil(x.DBOeh*x.P/3/250)+1:x.larg;
 const comp=auto?Math.ceil(Math.max(St/2/larg,3.5*x.P/(2*larg),5.5*x.Q/(x.poro*0.5*2*larg))-1e-9):x.comp;
 const A=comp*larg,At=2*A;
 const vol=h=>larg*h*(comp+Math.SQRT2*h),Vs=vol(0.5),Vc=vol(0.6);
 return {comp,larg,Vs,Vc,transv:x.DBOeh*x.P/3/larg,Ci,St,Su:St/2,A,At,EH:At/x.P,HLR:x.Q/At,Ts:At*0.5*x.poro/x.Q,carga:Ci*x.Q/At,roseaux:4*At};
}
const tipos=[['Coletor da rede',1,1.09,0.68],['Distribuidores, 1.º andar',3,1.12,0.73],['Repartidores, 1.º andar',6,1.10,0.68],['Distribuidores, 2.º andar',2,1.08,0.65],['Repartidores, 2.º andar',8,1.04,0.58]];
function coletor(x){
 const [,nt,eps,rho]=tipos[x.tipo||0],Q=x.Qp/nt;
 const Dc=(x.man*Q/(0.3117*Math.sqrt(x.i)))**(3/8);
 const D=[32,40,50,63,75,90,110,125,160,200,250,315,400,500].map(v=>v/1000).find(v=>v>=Dc);
 if(!D)return null;
 const S=Math.PI*D*D/4,V=x.K*(D/4)**(2/3)*Math.sqrt(x.i);
 return {nt,Q,Dc,D,S,V,QH:S*V,Vh:eps*V,h:rho*D};
}
function camadas(lado,livre){
 let topo=lado-2*Math.SQRT2*livre,total=0;
 const v=[['camada filtrante',0.5],['camada de transição',0.15],['camada de drenagem',0.25]].map(([nome,e])=>{const base=topo-2*Math.SQRT2*e,V=(topo+base)/2*e*base;topo=base;total+=V;return [nome,V]});
 return topo>0?{v,total}:null;
}
function volumes(lado,livre,nc){const c=camadas(lado,livre);return c?[...c.v.map(([k,V])=>[`Volume da ${k}`,n(V,1)+' m³']),['Volume por compartimento (sem revancha)',n(c.total,1)+' m³'],[`Volume total (${nc} compartimentos)`,n(c.total*nc,1)+' m³']]:[]}
function naoMedido(){
 const x=ler('m');
 if(!x){rm1.innerHTML=rm2.innerHTML=linhas([['Preencha os dados','todos com valores positivos']]);}else{
  const y={...x};for(const k of ['DCO','DBO','MES','NTK'])y[k]=x[k]*x.P/x.Q;
  const a=filtro(y),b=filtro2(y);
  rm1.innerHTML=linhas([...Object.keys(a.S).map(k=>[`Superfície segundo ${k}`,n(a.S[k])+' m²']),['Fator limitante',a.lim],['Lado do compartimento',n(a.c,1)+' m'],['Total (3 compartimentos)',n(a.At)+' m²'],['Superfície por EH',n(a.EH)+' m²/EH'],['Volume por descarga',n(a.V)+' m³'],['Descargas por dia',n(a.N,1)],...volumes(a.c,0.5,3)]);
  rm2.innerHTML=linhas([...Object.keys(b.S).map(k=>[`Superfície segundo ${k}`,n(b.S[k])+' m²']),['Fator limitante',b.lim],['Lado do compartimento',n(b.c,1)+' m'],['Total (2 compartimentos)',n(b.At)+' m²'],...Object.keys(b.out).map(k=>[`${k} no efluente tratado`,n(b.out[k]/x.Q,1)+' mg/L']),...volumes(b.c,0.3,2)]);
 }
 const h=ler('mh'),r=h&&horizontal(h);
 rmh.innerHTML=r?linhas([['Superfície total necessária',n(r.St,1)+' m²'],['Total adotado',n(r.At)+' m²'+(r.At<r.St?' (INSUFICIENTE)':'')],['Superfície por EH',n(r.EH)+' m²/EH'],['Tempo de retenção',n(r.Ts)+' dias'],['Carga orgânica',n(r.carga)+' g/m²/d'],['Roseaux estimados',n(r.roseaux,0)+' plantas'],...linhasFH(r)]):linhas([['Verifique os dados','valores positivos']]);
}
function linhasFH(r){return [['Comprimento de cada compartimento',n(r.comp)+' m'],['Largura de cada compartimento',n(r.larg)+' m'],['Carga na secção transversal',n(r.transv,1)+' g/m²/d'+(r.transv>=250?' (EXCESSIVA)':'')],['Volume da camada saturada (0,50 m)',n(r.Vs,1)+' m³'],['Volume da camada de transição (0,10 m)',n(r.Vc-r.Vs,1)+' m³'],['Volume por compartimento',n(r.Vc,1)+' m³'],['Volume total (2 compartimentos)',n(2*r.Vc,1)+' m³']]}
function ler(id){const o={};for(const el of document.getElementById(id).elements){if(!el.name)continue;o[el.name]=Number(el.value);if(el.name=="tipo")continue;if(!(o[el.name]>0&&isFinite(o[el.name]))||(el.name=='ang'&&o[el.name]>90))return null}return o}
function calc(){
 const erro=linhas([['Verifique os dados','todos os valores devem ser positivos (inclinação até 90°)']]);
 let x=ler('d');
 if(x){const r=degrilleur(x);rd.innerHTML=linhas([['Superfície da grelha',n(r.S,4)+' m²'],['Razão O',n(r.O)],['Comprimento molhado',n(r.L)+' m'],['Largura',n(r.l)+' m'],['Perda de carga',n(r.dh,4)+' m'],['Altura máxima',n(r.H,3)+' m']])}else rd.innerHTML=erro;
 x=ler('h');let r=x&&horizontal(x);
 rh.innerHTML=r?linhas([['CBO₅ à saída do UASB',n(r.Ci)+' mg/L'],['Superfície total necessária',n(r.St,1)+' m²'],['Necessária por compartimento',n(r.Su,1)+' m²'],['Compartimento adotado',n(r.A)+' m²'+(r.A<r.Su?' (INSUFICIENTE)':'')],['Total (2 compartimentos)',n(r.At)+' m²'],['Superfície por EH',n(r.EH)+' m²/EH'],['Carga hidráulica',n(r.HLR,3)+' m³/m²/d'],['Tempo de retenção (camada saturada de 0,50 m)',n(r.Ts)+' dias'],['Carga orgânica',n(r.carga)+' g/m²/d'],['Roseaux estimados',n(r.roseaux,0)+' plantas'],...linhasFH(r)]):erro;
 x=ler('t');r=x&&coletor(x);
 rt.innerHTML=r?linhas([['Número de tubos',r.nt],['Caudal por tubo',n(r.Q,5)+' m³/s'],['Diâmetro calculado',n(r.Dc,4)+' m'],['Diâmetro normalizado',n(r.D,3)+' m'],['Secção plena',n(r.S,4)+' m²'],['Velocidade a secção plena',n(r.V,3)+' m/s'],['Caudal a secção plena',n(r.QH,5)+' m³/s'],['Velocidade de escoamento',n(r.Vh,3)+' m/s'],['Altura de água',n(r.h,3)+' m']]):erro;
 x=ler('f');
 if(x){const r=filtro(x);rf.innerHTML=linhas([...Object.keys(r.S).map(k=>[`Superfície segundo ${k}`,n(r.S[k])+' m²'+(r.M[k]?` (carga ${n(r.M[k],0)} g/d)`:'')]),['Fator limitante',`${r.lim}: ${n(r.Su,1)} m²`],['Lado do compartimento quadrado',n(r.c,1)+' m'],['Superfície de um compartimento',n(r.A)+' m²'],['Total (3 compartimentos)',n(r.At)+' m²'],['Superfície por EH',n(r.EH)+' m²/EH'],['Volume por descarga',n(r.V)+' m³'],['Caudal de alimentação',n(r.Qal,1)+' m³/h ('+n(r.q)+' m³/min)'],['Descargas por dia',n(r.N,1)],['Duração da alimentação',n(r.T,1)+' min'],['Roseaux estimados',n(r.roseaux,0)+' plantas'],...volumes(r.c,0.5,3)]);
 atualizarResumo([['Filtro vertical','1.º andar'],['Fator limitante',r.lim],['População',n(x.P,0)+' EH'],['Superfície total',n(r.At)+' m²'],['Por equivalente',n(r.EH)+' m²/EH']]);
 }else {rf.innerHTML=erro;atualizarResumo([['Estado','Dados incompletos'],['Ação','Verificar os campos']]);}
 if(x){const r=filtro2(x);r2.innerHTML=linhas([...Object.keys(r.M).map(k=>[`${k} à saída do 1.º andar`,`${n(r.M[k],1)} g/d (${n(r.M[k]/x.Q)} mg/L)`]),...Object.keys(r.S).map(k=>[`Superfície segundo ${k}`,n(r.S[k])+' m²']),['Fator limitante',`${r.lim}: ${n(r.Su,1)} m²`],['Lado do compartimento',n(r.c,1)+' m'],['Total (2 compartimentos)',n(r.At)+' m²'],['Superfície por EH',n(r.EH)+' m²/EH'],['Roseaux estimados',n(r.roseaux,0)+' plantas'],...Object.keys(r.out).map(k=>[`${k} no efluente tratado`,n(r.out[k]/x.Q,1)+' mg/L']),...volumes(r.c,0.3,2)])}else r2.innerHTML=erro;
}
function inicializarPaginaModulo(id){
 adicionarMarcaInstitucional();
 const modulos={
  degrilleur:{titulo:'Dégrilleur (grelha manual)',campos:campos.d},
  fv1:{titulo:'Filtro vertical, 1.º andar (efluente medido)',campos:campos.f},
  fv2:{titulo:'Filtro vertical 2.º andar (medido)',dependencia:'fv1'},
  fh:{titulo:'Filtro horizontal (medido), após reator UASB',campos:campos.h},
  'nm-fv1':{titulo:'Filtro vertical 1.º andar (não medido)',campos:[['P','População (EH)',''],['Q','Caudal médio diário (m³/d)',''],['DCO','CQO (g/EH/d)',''],['DBO','CBO₅ (g/EH/d)',50],['MES','SST (g/EH/d)',''],['NTK','NTK (g/EH/d)',''],['lame','Lâmina de água (m)',0.03]]},
  'nm-fv2':{titulo:'Filtro vertical 2.º andar (não medido)',dependencia:'nm-fv1'},
  'nm-fh':{titulo:'Filtro horizontal (não medido)',campos:campos.h},
  tubos:{titulo:'Tubagens',campos:campos.t},
  chegada:{titulo:'Caixa de chegada',caixa:true},
  reparticao:{titulo:'Caixa de repartição',caixa:true},
  noue:{titulo:'Vala de infiltração',caixa:true}
 };
 const modulo=modulos[id];
 if(!modulo)throw new Error(`Página de módulo desconhecida: ${id}`);
 const form=document.getElementById('module-form'),saida=document.getElementById('module-result'),imprimir=document.getElementById('module-print');
 document.title=`${T(modulo.titulo)} · SystemEHeSA`;
 const criarCampo=([nome,titulo,valor])=>{
  const label=document.createElement('label'),input=document.createElement('input');
  label.append(document.createTextNode(titulo));input.name=nome;input.type='number';input.step='any';
  if(valor!=='')input.value=valor;
  label.append(input);return label;
 };
 const criarSelect=(nome,titulo,opcoes)=>{
  const label=document.createElement('label'),select=document.createElement('select');
  label.append(document.createTextNode(titulo));select.name=nome;
  opcoes.forEach(([texto,valor])=>select.add(new Option(texto,valor)));
  label.append(select);return label;
 };
 if(modulo.campos)modulo.campos.forEach(campo=>form.append(criarCampo(campo)));
 if(id==='fv1')form.append(criarSelect('ref','Cargas de referência',[['Mínimas (como no programa)','2'],['Recomendadas (tese)','1']]));
 if(['fh','nm-fh'].includes(id))form.prepend(criarSelect('modo','Dimensões',[['Automáticas','1'],['Manuais','2']]));
 if(id==='tubos')form.prepend(criarSelect('tipo','Tipo de tubagem',tipos.map(([titulo],i)=>[titulo,String(i)])));
 if(modulo.caixa){
  form.append(criarSelect('forma','Forma',[['Cilíndrica','c'],['Retangular','r']]));
  [['D','Diâmetro (m), cilíndrica'],['L','Comprimento (m), retangular'],['W','Largura (m), retangular'],['h','Altura (m)']].forEach(([nome,titulo])=>form.append(criarCampo([nome,titulo,''])));
 }
 form.append(form.querySelector('button[type="submit"]'));
 if(modulo.dependencia){
  const ajuda=document.createElement('p'),link=document.createElement('a');
  ajuda.append(document.createTextNode('Este cálculo usa os dados guardados da etapa anterior: '));
  link.href=`${modulo.dependencia}.html`;link.textContent=modulos[modulo.dependencia].titulo;ajuda.append(link);
  form.before(ajuda);
 }
 const navegar=[
  ['degrilleur','Dégrilleur'],['fv1','Filtro vertical 1.º andar (medido)'],['fv2','Filtro vertical 2.º andar (medido)'],
  ['fh','Filtro horizontal (medido)'],['nm-fv1','Filtro vertical 1.º andar (não medido)'],['nm-fv2','Filtro vertical 2.º andar (não medido)'],
  ['nm-fh','Filtro horizontal (não medido)'],['tubos','Tubagens'],['chegada','Caixa de chegada'],['reparticao','Caixa de repartição'],['noue','Vala de infiltração']
 ];
 const nav=document.getElementById('module-nav');
 nav.replaceChildren();
 const inicio=document.createElement('a');inicio.href='../index.html';inicio.textContent='Início';nav.append(inicio);
 const detalhes=document.createElement('details'),resumo=document.createElement('summary'),lista=document.createElement('ul');
 resumo.textContent='Cálculo ▾';
 navegar.forEach(([chave,titulo])=>{const li=document.createElement('li'),a=document.createElement('a');a.href=`${chave}.html`;a.textContent=titulo;if(chave===id)a.setAttribute('aria-current','page');li.append(a);lista.append(li)});
 detalhes.append(resumo,lista);nav.append(detalhes);
 const dadosChave=`systemehesa-calculo-${modulo.dependencia||id}`;
 const guardarEtapa=valores=>{
  try{localStorage.setItem(dadosChave,JSON.stringify(valores));return true}
  catch(error){console.error('Não foi possível guardar os dados da etapa anterior.',error);return false}
 };
 const lerFormulario=()=>{
  const valores={};
  for(const campo of form.elements){
   if(!campo.name)continue;
   if(campo.name==='forma'){valores.forma=campo.value;continue}
   if(modulo.caixa&&((valores.forma==='c'&&['L','W'].includes(campo.name))||(valores.forma==='r'&&campo.name==='D')))continue;
   if(campo.name==='modo'||campo.name==='tipo'||campo.name==='ref'){valores[campo.name]=Number(campo.value);continue}
   const valor=Number(campo.value);
   if(!(valor>0&&Number.isFinite(valor))||(campo.name==='ang'&&valor>90))return null;
   valores[campo.name]=valor;
  }
  if(modulo.caixa){
   const medidas=valores.forma==='c'?['D','h']:['L','W','h'];
   if(medidas.some(chave=>!(valores[chave]>0&&Number.isFinite(valores[chave]))))return null;
  }
  return valores;
 };
 const erro=linhas([['Verifique os dados','todos os valores devem ser positivos']]);
 const calcular=()=>{
  let x=modulo.dependencia?null:lerFormulario(),resultado;
  let erroLeitura=false;
  if(modulo.dependencia){
   try{x=JSON.parse(localStorage.getItem(dadosChave)||'null')}
   catch(error){console.error('Não foi possível ler os dados da etapa anterior.',error);erroLeitura=true;saida.innerHTML=linhas([['Verifique os dados','Não foi possível ler os dados da etapa anterior.']])}
   if(!x&&!erroLeitura)saida.innerHTML=linhas([['Dados incompletos','Calcule primeiro a etapa anterior nesta aplicação.']]);
  }
  if(!modulo.dependencia&&!x){saida.innerHTML=erro}
  else if(x){
   let r,rows=[];
   if(id==='degrilleur'){
    r=degrilleur(x);rows=[['Superfície da grelha',n(r.S,4)+' m²'],['Razão O',n(r.O)],['Comprimento molhado',n(r.L)+' m'],['Largura',n(r.l)+' m'],['Perda de carga',n(r.dh,4)+' m'],['Altura máxima',n(r.H,3)+' m']];
   }else if(id==='fv1'){
    r=filtro(x);rows=[...Object.keys(r.S).map(k=>[`Superfície segundo ${k}`,n(r.S[k])+' m²'+(r.M[k]?` (carga ${n(r.M[k],0)} g/d)`:'')]),['Fator limitante',`${r.lim}: ${n(r.Su,1)} m²`],['Lado do compartimento quadrado',n(r.c,1)+' m'],['Superfície de um compartimento',n(r.A)+' m²'],['Total (3 compartimentos)',n(r.At)+' m²'],['Superfície por EH',n(r.EH)+' m²/EH'],['Volume por descarga',n(r.V)+' m³'],['Caudal de alimentação',n(r.Qal,1)+' m³/h ('+n(r.q)+' m³/min)'],['Descargas por dia',n(r.N,1)],['Duração da alimentação',n(r.T,1)+' min'],['Roseaux estimados',n(r.roseaux,0)+' plantas'],...volumes(r.c,0.5,3)];
    if(!guardarEtapa(x))rows.push(['Dados da etapa anterior não guardados','Verifique as permissões de armazenamento do navegador.']);
   }else if(id==='fv2'){
    r=filtro2(x);rows=[...Object.keys(r.M).map(k=>[`${k} à saída do 1.º andar`,`${n(r.M[k],1)} g/d (${n(r.M[k]/x.Q)} mg/L)`]),...Object.keys(r.S).map(k=>[`Superfície segundo ${k}`,n(r.S[k])+' m²']),['Fator limitante',`${r.lim}: ${n(r.Su,1)} m²`],['Lado do compartimento',n(r.c,1)+' m'],['Total (2 compartimentos)',n(r.At)+' m²'],['Superfície por EH',n(r.EH)+' m²/EH'],['Roseaux estimados',n(r.roseaux,0)+' plantas'],...Object.keys(r.out).map(k=>[`${k} no efluente tratado`,n(r.out[k]/x.Q,1)+' mg/L']),...volumes(r.c,0.3,2)];
   }else if(id==='fh'||id==='nm-fh'){
    r=horizontal(x);
    if(r)rows=[['CBO₅ à saída do UASB',n(r.Ci)+' mg/L'],['Superfície total necessária',n(r.St,1)+' m²'],['Necessária por compartimento',n(r.Su,1)+' m²'],['Compartimento adotado',n(r.A)+' m²'+(r.A<r.Su?' (INSUFICIENTE)':'')],['Total (2 compartimentos)',n(r.At)+' m²'],['Superfície por EH',n(r.EH)+' m²/EH'],['Carga hidráulica',n(r.HLR,3)+' m³/m²/d'],['Tempo de retenção (camada saturada de 0,50 m)',n(r.Ts)+' dias'],['Carga orgânica',n(r.carga)+' g/m²/d'],['Roseaux estimados',n(r.roseaux,0)+' plantas'],...linhasFH(r)];
   }else if(id==='nm-fv1'||id==='nm-fv2'){
    if(id==='nm-fv1'&&!guardarEtapa(x))rows.push(['Dados da etapa anterior não guardados','Verifique as permissões de armazenamento do navegador.']);
    const estimado={...x};
    for(const chave of ['DCO','DBO','MES','NTK'])estimado[chave]=x[chave]*x.P/x.Q;
    r=id==='nm-fv1'?filtro(estimado):filtro2(estimado);
    if(id==='nm-fv1')rows=[...Object.keys(r.S).map(k=>[`Superfície segundo ${k}`,n(r.S[k])+' m²']),['Fator limitante',r.lim],['Lado do compartimento',n(r.c,1)+' m'],['Total (3 compartimentos)',n(r.At)+' m²'],['Superfície por EH',n(r.EH)+' m²/EH'],['Volume por descarga',n(r.V)+' m³'],['Descargas por dia',n(r.N,1)],...volumes(r.c,0.5,3)];
    else rows=[...Object.keys(r.S).map(k=>[`Superfície segundo ${k}`,n(r.S[k])+' m²']),['Fator limitante',r.lim],['Lado do compartimento',n(r.c,1)+' m'],['Total (2 compartimentos)',n(r.At)+' m²'],...Object.keys(r.out).map(k=>[`${k} no efluente tratado`,n(r.out[k]/x.Q,1)+' mg/L']),...volumes(r.c,0.3,2)];
   }else if(id==='tubos'){
    r=coletor(x);
    if(r)rows=[['Número de tubos',r.nt],['Caudal por tubo',n(r.Q,5)+' m³/s'],['Diâmetro calculado',n(r.Dc,4)+' m'],['Diâmetro normalizado',n(r.D,3)+' m'],['Secção plena',n(r.S,4)+' m²'],['Velocidade a secção plena',n(r.V,3)+' m/s'],['Caudal a secção plena',n(r.QH,5)+' m³/s'],['Velocidade de escoamento',n(r.Vh,3)+' m/s'],['Altura de água',n(r.h,3)+' m']];
   }else if(modulo.caixa){
    const volume=(x.forma==='c'?Math.PI*x.D**2/4:x.L*x.W)*x.h;
    if(volume>0&&Number.isFinite(volume))rows=[['Volume',n(volume)+' m³']];
   }
   resultado=rows.length?linhas(rows):linhas([['Verifique os dados','todos os valores devem ser positivos']]);
   saida.innerHTML=resultado;
  }
  saida.hidden=false;imprimir.hidden=false;aplicarIdioma(document.querySelector('main'));
 };
 saida.hidden=true;
 form.addEventListener('submit',evento=>{evento.preventDefault();calcular()});
 form.addEventListener('input',()=>{saida.replaceChildren();saida.hidden=true;imprimir.hidden=true});
 form.addEventListener('change',()=>{saida.replaceChildren();saida.hidden=true;imprimir.hidden=true});
 imprimir.addEventListener('click',()=>window.print());
 addEventListener('afterprint',()=>{form.querySelectorAll('input').forEach(campo=>{campo.value=''});form.querySelectorAll('select').forEach(campo=>{campo.selectedIndex=0});saida.replaceChildren();saida.hidden=true;imprimir.hidden=true});
 aplicarIdioma(document.querySelector('main'));
}
if(document.body.dataset.modulePage)inicializarPaginaModulo(document.body.dataset.modulePage);
else if(document.body.hasAttribute('data-home-page')){
 aplicarIdioma();
 inicializarNavegacaoHome();
 const encaminhar=()=>{
  const destino=location.hash.slice(1);
  if(document.querySelector(`.quick-card[href="modulos/${destino}.html"]`))location.replace(`modulos/${destino}.html`);
  else if(['atividades','devis'].includes(destino))location.replace(`legacy.html#${destino}`);
 };
 addEventListener('hashchange',encaminhar);encaminhar();
}
else{
adicionarMarcaInstitucional();
for(const id in campos)document.getElementById(id).innerHTML=campos[id].map(([k,t,v])=>`<label>${t}<input name="${k}" type="number" step="any" value="${v}"></label>`).join('')+(id=='f'?'<label>Cargas de referência<select name="ref"><option value="2">Mínimas (como no programa)</option><option value="1">Recomendadas (tese)</option></select></label>':'');
function resultadoPorId(id){return [...document.querySelectorAll('[data-resultado]')].find(resultado=>resultado.dataset.resultado===id)}
function atualizarBotaoImprimir(){
 const id=location.hash.slice(1)||'inicio',resultado=resultadoPorId(id);
 imp.hidden=id==='devis'?false:!resultado||resultado.hidden;
}
function esconderResultado(id){
 const resultado=resultadoPorId(id);
 if(resultado)resultado.hidden=true;
 if(id==='fv1'){const segundo=resultadoPorId('fv2');if(segundo)segundo.hidden=true}
 if(id==='nm-fv1'){const segundo=resultadoPorId('nm-fv2');if(segundo)segundo.hidden=true}
 atualizarBotaoImprimir();
}
function calcularModulo(id){
 switch(id){
  case 'degrilleur':case 'fv1':case 'fv2':case 'fh':case 'tubos':calc();break;
  case 'nm-fv1':case 'nm-fv2':case 'nm-fh':naoMedido();break;
  case 'chegada':case 'reparticao':case 'noue':caixas();break;
  default:throw new Error(`Módulo de cálculo desconhecido: ${id}`);
 }
 const resultado=resultadoPorId(id);
 if(!resultado)throw new Error(`Área de resultados não encontrada: ${id}`);
 resultado.hidden=false;
 aplicarIdioma(resultado);
 atualizarBotaoImprimir();
}
function ir(){
 let id=location.hash.slice(1);const ps=[...document.querySelectorAll('.p')];
 if(!ps.some(p=>p.id===id))id='inicio';
 ps.forEach(p=>p.hidden=['inicio','plantas','modulos'].includes(p.id)?id!=='inicio':p.id!==id);
 document.querySelectorAll('.resultado-calculo').forEach(resultado=>{resultado.hidden=true});
 document.querySelectorAll('nav a').forEach(a=>a.hash==='#'+id?a.setAttribute('aria-current','page'):a.removeAttribute('aria-current'));
 document.querySelectorAll('nav details').forEach(d=>d.open=false);
 imp.textContent=id==='devis'?'Imprimir fatura / guardar em PDF':'Imprimir / guardar em PDF';document.body.classList.toggle('devis',id==='devis');atualizarBotaoImprimir();
}
imp.addEventListener('click',()=>{orc();aplicarIdioma();print()});
addEventListener('afterprint',limparFormularioAtivo);
t.insertAdjacentHTML('afterbegin','<label>Tipo de tubagem<select name="tipo">'+tipos.map((v,i)=>`<option value="${i}">${v[0]}</option>`).join('')+'</select></label>');
for(const f of document.querySelectorAll('.cx')){
 f.innerHTML='<label>Forma<select name="forma"><option value="c">Cilíndrica</option><option value="r">Retangular</option></select></label>'+[['D','Diâmetro (m), cilíndrica'],['L','Comprimento (m), retangular'],['W','Largura (m), retangular'],['h','Altura (m)']].map(([k,v])=>`<label>${v}<input name="${k}" type="number" step="any" min="0"></label>`).join('');
}
const caixas=()=>{
 const erro=linhas([['Verifique os dados','todos os valores devem ser positivos']]);
 for(const f of document.querySelectorAll('.cx')){
  const g=k=>Number(f.elements[k].value),V=(f.elements.forma.value=='c'?Math.PI*g('D')**2/4:g('L')*g('W'))*g('h');
  document.getElementById('r-'+f.id.slice(2)).innerHTML=V>0&&isFinite(V)?linhas([['Volume',n(V)+' m³']]):erro;
 }
};
const itens=[];
const catalogo=[["Preparação e terraplenagem","Levantamento topográfico","ha",182027],["Preparação e terraplenagem","Estaleiro, desmatação, decapagem e drenagem do terreno","m³",3143],["Preparação e terraplenagem","Terraplenagem em massa","m³",11225],["Preparação e terraplenagem","Escavação de valas para tubagens","m³",13470],["Preparação e terraplenagem","Evacuação de terras sobrantes","m³",1796],["Preparação e terraplenagem","Caminho de acesso e áreas de circulação","un",215520],["Canalizações","Tubagem PVC DN63, fornecimento e assentamento","m",3143],["Canalizações","Tubagem PVC DN125, fornecimento e assentamento","m",8082],["Maçonaria e equipamentos anexos","Caixas de distribuição, recolha, visita e sifonagem","un",2155200],["Maçonaria e equipamentos anexos","Canal de gradagem, dégrilleur e medidor Venturi","un",1234750],["Impermeabilização","Geomembrana PEAD 1,5 mm com geotêxtil","m²",17960],["Enchimento FV 1.º andar","Material drenante 2/8, 0,50 m","m³",674],["Enchimento FV 1.º andar","Material drenante 3/20, 0,15 m","m³",674],["Enchimento FV 1.º andar","Material drenante 20/60, 0,25 m","m³",898],["Enchimento FV 1.º andar","Argila, espalhamento e compactação","m³",674],["Enchimento FV 1.º andar","Distribuição em inox DN40 e DN32","m",11494],["Enchimento FV 1.º andar","Placas anti-escavação em betão","un",22450],["Enchimento FV 1.º andar","Drenos PEAD DN110 e DN125","m",8082],["Enchimento FV 1.º andar","Tubos de ventilação DN100 e DN65","m",84897],["Enchimento FV 1.º andar","Chapéus de ventilação em inox","un",44900],["Enchimento FV 2.º andar","Areia siliciosa de aluvião, 0,30 m","m³",4490],["Enchimento FV 2.º andar","Material drenante 5/10, 0,15 m","m³",674],["Enchimento FV 2.º andar","Material drenante 20/40, 0,25 m","m³",898],["Enchimento FV 2.º andar","Distribuição em inox DN50 e DN32","m",21952],["Enchimento FV 2.º andar","Suportes em inox para tubos de repartição","un",26940],["Equipamentos diversos","Descarregador (trop-plein) em betão armado","un",314300],["Equipamentos diversos","Canal Venturi","un",359200],["Equipamentos diversos","Sifão auto-ferrante","un",2155200],["Equipamentos diversos","Arrelvamento de taludes e envolvente","un",224500],["Equipamentos diversos","Plantação (macrófitas)","m²",674],["Equipamentos diversos","Válvula antirretorno DN63","un",538800],["Equipamentos diversos","Vedação e portão","un",449000],["Equipamentos diversos","Tampas, arranjos exteriores e diversos","un",291850]];
const sel=o.elements.sel;
sel.add(new Option('— escolha uma atividade —',''));
for(const cap of new Set(catalogo.map(x=>x[0]))){const g=document.createElement('optgroup');g.label=cap;catalogo.forEach((x,i)=>{if(x[0]===cap)g.append(new Option(x[1],i))});sel.append(g)}
sel.add(new Option('Outra (escrever ao lado)','x'));
sel.addEventListener('change',()=>{const x=catalogo[sel.value];if(sel.value!==''&&x){o.elements.u.value=x[2];o.elements.pu.value=x[3];o.elements.outra.value=''}});
function el(tag,texto,classe){const e=document.createElement(tag);if(texto!==undefined)e.textContent=texto;if(classe)e.className=classe;return e}
function linha(valores,tag='td'){const tr=el('tr');valores.forEach((v,i)=>tr.append(el(tag,v,i>2?'num':'')));return tr}
function orc(){
 const HT=itens.reduce((t,i)=>t+i.q*i.pu,0),pct=Math.max(0,Number(iva.value)||0),TVA=HT*pct/100,TTC=HT+TVA,c=Number(cambio.value);
 const agora=new Date(),carimbo=[agora.getFullYear(),agora.getMonth()+1,agora.getDate(),agora.getHours(),agora.getMinutes(),agora.getSeconds()].map((v,i)=>String(v).padStart(i?2:4,'0')).join('');
 const referencia=`${nome.value.trim()||T('ORCAMENTO')}-${carimbo}`;
 const dinheiro=v=>n(v)+' AOA';
 ro.replaceChildren(...itens.map((i,k)=>{const tr=linha([i.a,n(i.q)+' '+i.u,dinheiro(i.pu),dinheiro(i.q*i.pu)]),b=el('button','Remover');b.addEventListener('click',()=>{itens.splice(k,1);orc()});const td=el('td');td.append(b);tr.append(td);return tr}));
 tot.textContent=`${T('Sem IVA:')} ${dinheiro(HT)} | ${T('IVA:')} ${dinheiro(TVA)} | ${T('Total:')} ${dinheiro(TTC)}`+(c>0?` (${n(TTC/c)} €)`:'');
 const tab=el('table'),head=el('thead'),corpo=el('tbody');head.append(linha(['N.º','Designação','Unid.','Qtd.','P. unit. (AOA)','Total (AOA)'].map(T),'th'));
 let num=0;for(const cap of new Set(itens.map(i=>i.c||'Outras atividades'))){const tr=el('tr'),td=el('td',T(cap),'cap');td.colSpan=6;tr.append(td);corpo.append(tr);
  for(const i of itens.filter(i=>(i.c||'Outras atividades')===cap))corpo.append(linha([String(++num),i.c?T(i.a):i.a,i.u,n(i.q),n(i.pu),n(i.q*i.pu)]))}
 for(const [t,v] of [['Total sem IVA',HT],[`${T('IVA')} (${n(pct)} %)`,TVA],['Total com IVA',TTC],...(c>0?[['Equivalente em euros',TTC/c]]:[])]){const tr=el('tr'),td=el('td',T(t),'num');td.colSpan=5;tr.append(td,el('td',t.includes('euros')?n(v)+' €':n(v),'num'));corpo.append(tr)}
 tab.append(head,corpo);
 const assin=el('div',undefined,'assin');assin.append(el('p','O emissor: ______________________'),el('p','O cliente: ______________________'));
 fatura.replaceChildren(el('h1',T('Orçamento (fatura proforma)')),...[[T('Data'),new Date().toLocaleDateString(numeroLocale)],[T('Referência'),referencia],[T('Emitido por'),emissor.value],[T('Cliente'),cliente.value],[T('Projeto / local'),projeto.value]].filter(x=>x[1]).map(([k,v])=>el('div',k+': '+v)),el('br'),tab,assin,el('p',T('Documento estimativo. Não substitui uma fatura fiscal.')));
}
function limparFormularioOrcamento(){
 itens.length=0;
 o.reset();
 for(const id of ['nome','cliente','projeto','emissor','iva','cambio'])document.getElementById(id).value='';
 orc();
}
function esvaziarSecao(id){
 const secao=document.getElementById(id);
 if(!secao)return;
 secao.querySelectorAll('input').forEach(campo=>{campo.value=''});
 secao.querySelectorAll('select').forEach(campo=>{campo.selectedIndex=0});
}
function limparFormularioAtivo(){
 const id=location.hash.slice(1);
 if(id==='devis'){limparFormularioOrcamento();msg.textContent='';return}
 if(!id)return;
 esvaziarSecao(id);
 if(id==='fv2')esvaziarSecao('fv1');
 if(id==='nm-fv2')esvaziarSecao('nm-fv1');
 calc();naoMedido();caixas();
 document.querySelectorAll('.resultado-calculo').forEach(resultado=>{resultado.hidden=true});
 atualizarBotaoImprimir();aplicarIdioma();
}
add.addEventListener('click',()=>{const e=o.elements,x=e.sel.value!==''?catalogo[e.sel.value]:null,texto=x?x[1]:e.outra.value.trim();if(!texto){msg.textContent='Escolha uma atividade ou escreva outra.';return}if(!o.reportValidity())return;itens.push({c:x?x[0]:'',a:texto,u:e.u.value,q:Number(e.q.value),pu:Number(e.pu.value)});o.reset();orc()});
del.addEventListener('click',()=>{itens.pop();orc()});
o.addEventListener('submit',e=>e.preventDefault());
document.getElementById('devis').addEventListener('input',orc);orc();
const campo=(k,t,v='')=>`<label>${t}<input name="${k}" type="number" step="any" value="${v}"></label>`;
m.innerHTML=[['P','População (EH)'],['Q','Caudal médio diário (m³/d)'],['DCO','CQO (g/EH/d)'],['DBO','CBO₅ (g/EH/d)'],['MES','SST (g/EH/d)'],['NTK','NTK (g/EH/d)']].map(([k,t])=>campo(k,t)).join('')+campo('lame','Lâmina de água (m)',0.03);
mh.innerHTML=campos.h.map(([k,t,v])=>campo(k,t,['P','Q'].includes(k)?'':k=='DBOeh'?50:v)).join('');
for(const f of [document.getElementById('h'),mh])f.insertAdjacentHTML('afterbegin','<label>Dimensões<select name="modo"><option value="1">Automáticas</option><option value="2">Manuais</option></select></label>');
const CHAVE='systemehesa-orcamentos';
const limpar=o=>o&&Array.isArray(o.itens)&&o.itens.every(i=>i&&typeof i.a=='string'&&typeof i.u=='string'&&[i.q,i.pu].every(v=>Number.isFinite(v)&&v>=0))?{nome:String(o.nome||'').slice(0,80),cambio:String(o.cambio||''),cliente:String(o.cliente||'').slice(0,80),projeto:String(o.projeto||'').slice(0,80),emissor:String(o.emissor||'').slice(0,80),iva:String(o.iva??14),itens:o.itens.map(({c,a,u,q,pu})=>({c:String(c||''),a,u,q,pu}))}:null;
function todos(){const t=localStorage.getItem(CHAVE);const v=t?JSON.parse(t):[];if(!Array.isArray(v))throw 0;return v.map(limpar).filter(Boolean)}
function mostrarLista(sel=''){try{lista.replaceChildren(...todos().map(o=>new Option(o.nome,o.nome)));if(sel)lista.value=sel}catch{msg.textContent='Não foi possível ler os orçamentos guardados.'}}
function carregar(o){itens.splice(0,itens.length,...o.itens);nome.value=o.nome;cambio.value=o.cambio;cliente.value=o.cliente;projeto.value=o.projeto;emissor.value=o.emissor;iva.value=o.iva;orc()}
const atual=()=>({nome:nome.value.trim(),cambio:cambio.value,cliente:cliente.value,projeto:projeto.value,emissor:emissor.value,iva:iva.value,itens});
let pedido='';
function confirmar(chave,texto){if(pedido===chave){pedido='';return true}pedido=chave;msg.textContent=texto;return false}
gravar.addEventListener('click',()=>{const o=atual();if(!o.nome||!o.itens.length){msg.textContent='Indique um nome e adicione pelo menos uma linha.';return}
 try{const v=todos();if(v.some(x=>x.nome===o.nome)&&lista.value!==o.nome&&!confirmar('g'+o.nome,'Já existe um orçamento com este nome. Clique em Guardar outra vez para o substituir.'))return;
 localStorage.setItem(CHAVE,JSON.stringify([...v.filter(x=>x.nome!==o.nome),o]));mostrarLista(o.nome);limparFormularioOrcamento();msg.textContent='Orçamento guardado.'}catch{msg.textContent='Não foi possível guardar. Use Exportar ficheiro.'}});
abrir.addEventListener('click',()=>{try{const o=todos().find(x=>x.nome===lista.value);if(o){carregar(o);msg.textContent='Orçamento aberto.'}}catch{msg.textContent='Não foi possível abrir.'}});
apagar.addEventListener('click',()=>{const k=lista.value;if(!k||!confirmar('a'+k,`Clique em Eliminar outra vez para apagar "${k}".`))return;
 try{localStorage.setItem(CHAVE,JSON.stringify(todos().filter(x=>x.nome!==k)));mostrarLista();msg.textContent='Orçamento eliminado.'}catch{msg.textContent='Não foi possível eliminar.'}});
exportar.addEventListener('click',()=>{const a=document.createElement('a');a.href=URL.createObjectURL(new Blob([JSON.stringify(atual())],{type:'application/json'}));a.download='orcamento.json';a.click();setTimeout(()=>URL.revokeObjectURL(a.href),1000)});
importar.addEventListener('change',async()=>{const f=importar.files[0];if(!f)return;try{if(f.size>1e6)throw 0;const o=limpar(JSON.parse(await f.text()));if(!o)throw 0;carregar(o);msg.textContent='Ficheiro importado. Clique em Guardar para o manter.'}catch{msg.textContent='Ficheiro inválido.'}importar.value=''});
mostrarLista();
document.querySelectorAll('form[data-calculo]').forEach(form=>{
 const id=form.dataset.calculo,botao=document.createElement('button');
 botao.type='submit';botao.className='calcular';botao.textContent='Calcular';
 form.append(botao);
 form.addEventListener('submit',evento=>{evento.preventDefault();calcularModulo(id)});
 form.addEventListener('input',()=>esconderResultado(id));
 form.addEventListener('change',()=>esconderResultado(id));
});
document.querySelectorAll('[data-calcular]').forEach(botao=>botao.addEventListener('click',()=>calcularModulo(botao.dataset.calcular)));
addEventListener('hashchange',ir);ir();aplicarIdioma();
}
