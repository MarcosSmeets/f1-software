# Glossário de Domínio — Aerodinâmica F1

Guia rápido para devs não-aero contribuindo no AeroLab. Todas as descrições são pragmáticas, não acadêmicas.

## Coeficientes

| Termo | Símbolo | Descrição |
|-------|---------|-----------|
| **Coeficiente de sustentação** | CL | Downforce adimensional (CL < 0 = push-down em F1). Integrado sobre a área de referência e q. |
| **Coeficiente de arrasto** | CD | Resistência aerodinâmica adimensional. Menor = maior top-speed. |
| **Eficiência** | L/D | `|CL|/CD` — quanto downforce por unidade de drag. |

## Variáveis de voo do carro

| Termo | Unidade | Descrição |
|-------|---------|-----------|
| **Ride height** | mm | Altura do assoalho ao chão. Dianteira (FRH) e traseira (RRH) variam independentemente. |
| **Yaw (β)** | graus | Ângulo do carro relativo ao vento (curva). Afeta eficiência do sidepod/difusor. |
| **Rake** | graus | Inclinação FRH vs RRH (front baixo, rear alto). |
| **Pitch / roll** | graus | Inclinação longitudinal / lateral dinâmica. |

## Fenômenos

- **Ground effect**: downforce amplificado pela proximidade do assoalho → sensível a ride height.
- **Porpoising (stall)**: oscilação vertical por perda e re-ataque do ground effect — característico da era 2022+.
- **Wake / dirty air**: escoamento perturbado atrás do carro à frente; reduz downforce do seguidor.

## Ferramentas de desenvolvimento aero

| Termo | Descrição |
|-------|-----------|
| **CFD** | Computational Fluid Dynamics — simulação numérica (RANS/LES). Flexível, alto custo computacional. |
| **WTT** | Wind Tunnel Testing — modelo em escala (tipicamente 60%) em túnel móvel. Fidelidade alta mas regulamentada. |
| **ATR** | Aerodynamic Testing Restrictions — regulamento FIA que limita horas/ciclos de CFD e WTT, **sliding scale** por rank do campeonato anterior (top = menos, bottom = mais). |
| **MAUh** | Megacell Application Usage hours — métrica de consumo CFD dentro das ATR. |
| **Correlação** | Comparação pareada CFD ↔ WTT ↔ pista para validar modelos. Discrepância grande = modelo furado. |

## Numérica/estatística usada no AeroLab

| Termo | Descrição |
|-------|-----------|
| **LOESS** | Regressão local polinomial com peso por distância (kernel). Suaviza ruído preservando tendência. |
| **TPS (Thin Plate Spline)** | Interpolador 2D suave via kernel radial; bom para mapas ride-height × yaw. |
| **Bicubic** | Interpolação tensor-product em grid regular; usado em `AeroMapBuilder`. |
| **RK4** | Runge-Kutta 4ª ordem — integrador de streamlines em `StreamlineTracer`. |
| **Reynolds scaling** | Ajuste turbulent lei-de-potência entre escalas (túnel 60% ↔ full-scale). |
| **Paired t-test** | Compara baseline vs candidato em malha igual (mesmos pontos) — usado em Parts Evaluation. |
| **R² / RMSE** | Métricas de regressão em Correlation. |

## Leitura útil

- FIA F1 Sporting/Technical Regulations (seções ATR).
- Hucho, *Aerodynamics of Road Vehicles*.
- Katz, *Race Car Aerodynamics*.
