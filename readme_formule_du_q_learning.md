# Formule du Q-Learning

$$
Q[s, a] := (1 - \alpha) Q[s, a] + \alpha \left( r + \gamma \max_{a'} Q[s', a'] \right)
$$

## Explication des termes

| Symbole | Nom | Signification |
| :--- | :--- | :--- |
| $Q[s, a]$ | **Q-value** | La note enregistrée dans la Q-Table pour une action $a$ dans un état $s$. |
| $:=$ | **Affectation** | Signifie « devient » (on remplace l'ancienne note par la nouvelle). |
| $s$ | **État actuel** (*State*) | Ce que l'agent observe avant de jouer son coup. |
| $a$ | **Action** | La direction choisie par l'agent (`Up`, `Right`, `Down`, `Left`). |
| $\alpha$ | **Alpha** (*Learning Rate*) | Taux d'apprentissage (entre $0$ et $1$). Détermine le poids donné à la nouvelle expérience. |
| $1 - \alpha$ | **Poids de l'ancien savoir** | La part de l'ancienne note que l'on conserve. |
| $r$ | **Récompense** (*Reward*) | Le score immédiat reçu juste après l'action. |
| $\gamma$ | **Gamma** (*Discount Factor*) | Facteur d'actualisation (entre $0$ et $1$). Donne l'importance accordée aux récompenses futures. |
| $s'$ | **Nouvel état** (*Next State*) | Ce que l'agent observe après avoir effectué son déplacement. |
| $\max_{a'} Q[s', a']$ | **Meilleure note future** | La plus haute Q-value parmi toutes les actions possibles $a'$ depuis le nouvel état $s'$ ($0$ si fin de partie). |