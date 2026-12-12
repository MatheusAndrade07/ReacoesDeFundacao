# 🏗️ Reação de Fundação - Calculadora Automática

> **Software para cálculo automatizado de reações de fundação em torres metálicas, com importação XML, análise estrutural e relatórios detalhados em Excel.** 🚀

![Badge .NET 8](https://img.shields.io/badge/.NET%208-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Badge Windows Forms](https://img.shields.io/badge/Windows%20Forms-Desktop-blue?style=for-the-badge)

---

## 📋 Sobre o Projeto

O **Reação de Fundação** é uma ferramenta de engenharia civil desenvolvida para automatizar o processamento de dados brutos de análise estrutural. Ele resolve o problema manual de converter, agrupar e calcular reações de apoio para fundações de torres.

O sistema lê arquivos XML gerados por softwares de análise estrutural, aplica correções de convenção de sinais, converte unidades e gera um relatório Excel (`.xlsx`) formatado com cálculos de momentos fletores globais (**MX** e **MY**).

---

## ✨ Funcionalidades Principais

* **📂 Importação Inteligente:** Leitura automática de arquivos XML contendo reações de apoio (tag `summary_of_joint_support_reactions_for_all_load_cases`).
* **📐 Gerenciamento de Estruturas:** Criação de múltiplos grupos de estruturas (Torres) dentro do mesmo projeto.
* **🧭 Mapeamento por Quadrantes:**
    * Atribuição visual de nós aos quadrantes geométricos (**P, X, XY, Y**).
    * **Trava de Segurança:** Impede a atribuição de múltiplos nós ao mesmo quadrante, garantindo a integridade do cálculo.
* **🔢 Cálculo Automático:**
    * O cálculo atual preserva o sinal de **FY** e inverte o de **FZ**.
    * Conversão precisa de **kN** para **ton** (Fator: `0.101971621`).
* **📊 Exportação Excel (XLSX):**
    * Gera planilhas 100% formatadas.
    * Células mescladas por Hipótese.
    * Cálculo automático das Reações Globais.
* **💾 Persistência de Dados:** Salvar e carregar projetos completos em formato `.json`.

---

## 🛠️ Tecnologias Utilizadas

* **Linguagem:** C# (C-Sharp)
* **Framework:** .NET 8.0 (Windows Forms)
* **Manipulação de Excel:** [EPPlus](https://github.com/EPPlusSoftware/EPPlus)
* **Serialização:** System.Text.Json
* **Interface:** Windows Forms Nativo com suporte a High DPI.

---

## ⚙️ Instalação e Execução

### Compilar o código-fonte
1. Baixe ou clone este repositório.
2. Abra a solução (`.sln`) no **Visual Studio 2022**.
3. Restaure os pacotes NuGet.
4. Compile em modo **Release** ou **Debug**.

---

## 🚀 Como Usar (Workflow)

1. **Importar XML:** Clique em `Importar XML` e selecione o arquivo de saída do seu software de análise.
2. **Criar Estrutura:** Defina um nome para a torre (ex: "Torre T1") e crie o grupo.
3. **Definir Geometria:** Insira as distâncias da base:
* **Distância X:** Abertura da base no eixo X.
* **Distância Y:** Abertura da base no eixo Y.


4. **Atribuir Nós:**
* Selecione um nó na lista de importados.
* Escolha o quadrante correspondente (P, X, XY, Y).
* Clique em `Atribuir`.


5. **Calcular e Exportar:** Clique em `Calcular Estrutura` para gerar o relatório Excel final.

---

## Exemplo com quatro apoios

Importe [o XML de exemplo](exemplos/quatro-apoios.xml), crie uma estrutura e informe aberturas de 6 m em X e 10 m em Y. Confirme as aberturas. Atribua AP-01 a P, AP-02 a X, AP-03 a XY e AP-04 a Y. Clique em **Calcular Estrutura** e abra a aba **Cálculo** do arquivo gerado.

Para a hipótese *Vento A*, a coluna FZ por nó apresenta −1, +2, −3 e −4 toneladas-força, na ordem dos nós 1 a 4. A soma global é −6 toneladas-força. Com as dimensões acima, os momentos da planilha são MX = −12 e MY = −40 toneladas-força metro.

O exemplo registra o comportamento do programa com dados fictícios. A convenção de sinais do modelo de engenharia ainda requer um resultado independente de referência.

## 🧮 Lógica de Cálculo e Regras de Negócio

### 1. Convenção implementada no cálculo

A importação preserva os sinais do XML. Na conversão de unidades, o cálculo mantém o sinal das componentes longitudinal (FX) e transversal (FY) e inverte o da vertical (FZ). A correspondência com os eixos do modelo de origem ainda precisa ser conferida com um caso de referência.

Os campos `long_force`, `tran_force` e `vert_force` aceitam números finitos com ponto decimal, inclusive zero e notação científica, com sufixo `kN` opcional. Se faltar um valor ou se ele for inválido, a importação do arquivo é interrompida e a mensagem identifica o campo, o nó e a hipótese.

### 2. Conversão de Unidades

O sistema converte os valores de carga de Quilonewtons (kN) para Toneladas-força (ton) utilizando o fator de precisão:

* **Fórmula:** `Valor (ton) = Valor (kN) × 0.101971621`

### 3. Mapeamento de Quadrantes

Os nós da torre são identificados conforme sua posição geométrica para aplicação das fórmulas de momento:

* **Nó 1:** Quadrante P
* **Nó 2:** Quadrante X
* **Nó 3:** Quadrante XY
* **Nó 4:** Quadrante Y

### 4. Fórmulas de Reações Globais

As reações no centro da base (Globais) são calculadas cruzando os valores de carga vertical (**FZ**) de cada nó com as distâncias da torre (**DX** e **DY**):

* **Momento MX:** `((F1 + F4) × DX/2) - ((F2 + F3) × DX/2)`
* **Momento MY:** `((F3 + F4) × DY/2) - ((F1 + F2) × DY/2)`
* **Somatórias:** O sistema também gera a soma total de FX, FY e FZ para cada hipótese.

### 5. Ordenação de Hipóteses

O algoritmo de ordenação é customizado para tratar nomenclaturas complexas de engenharia (Alfanumérico):

1. **Prioridade Numérica:** `1, 2, 3...`
2. **Sufixos Especiais:** `1D, 1S, 2D...`

---

## 🖥️ Requisitos de Sistema

* **SO:** Windows 10 ou 11 (64 bits).
* **Memória:** Mínimo 4GB RAM.
* **Software Auxiliar:** Microsoft Excel (para abrir os relatórios gerados).

---
<div align="center">
<sub>Desenvolvido com ☕ e C# para agilizar a engenharia.</sub>
</div>
