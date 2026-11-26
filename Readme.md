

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