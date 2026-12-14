

## Entraîner ou évaluer le serpent

```bash
dotnet run -sessions 10 -save models/10sess.txt -visual off
dotnet run -visual on -load models/100sess.txt -sessions 10 -dontlearn -step-by-step
```

Options disponibles :
- `-sessions <nombre>` : nombre de parties.
- `-save <chemin>` : sauvegarde de la Q-table.
- `-load <chemin>` : chargement d'une Q-table.
- `-visual <on|off>` : activation ou désactivation de Raylib.
- `-dontlearn` : désactive les mises à jour de l'agent.
- `-step-by-step` : avance pas à pas avec la touche flèche droite en mode visuel.

Une partie prend fin après 500 déplacements sans manger de pomme verte (en plus de la collision ou de la limite absolue de 10 000 déplacements). Ce timeout reçoit la même pénalité que la mort et le compteur est réinitialisé à chaque nouvelle partie.

## Commandes dotnet utiles:

- dotnet run => Build et run le programme
- dotnet build => Compile le programme
- dotnet clean => Supprime les dossiers obj et bin

- dotnet add package <NomDuPaquet> => Installe une librairie au projet
- dotnet remove package <NomDuPaquet> => Remove le package

- dotnet new gitignore



## Mise à jour de la Q-Table:



      0
      0
000P00H00
      S
      S
      0


State[0] = [H: Rien; R: Rien; B: Danger; L: Pomme][0, 0, 0, 0]
Je tire aléatoirement et je tombe sur L

     0
     0
000P0HS00
     0
     0
     0

State[1] = [H: Rien; R: Danger; B: Rien; L: Pomme][0, 0, 0, 0]


Si dans ma simulation je ne retombe jamais sur l'état State[0] avec une pomme mangé au coup n+1 le score de Pomme pour cette état n'augmentera jamais ?