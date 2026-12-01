# Conception — Yasmina

BF dont je suis responsable : BF-01 (barre d'inventaire), BF-02 (carte), BF-04 (attaquer un ennemi)

## 1. Matrice CRUD de mes données

| Donnée | Persistante? | C · Créer | R · Lire | U · Modifier | D · Supprimer |
|---|---|---|---|---|---|
| Contenu de l'inventaire (cases : objet + quantité) | Non | BF-01 · Inventory (`AjouterItem()` crée un InventorySlot quand ItemPickup ou TreasureChest ajoute un objet dans une case vide) | BF-01 · InventoryBar (`Refresh()` lit chaque case avec `GetSlot()` pour afficher l'icône et la quantité); BF-11 · BattleController (`CanHeal()` lit `Compter(potion)`) | BF-01 · Inventory (`AjouterItem()` augmente la quantité d'une pile existante); BF-11 · BattleController (`HealTurn()` appelle `RetirerItem(potion)` : quantité −1) | BF-01 · Inventory (`RetirerItem()` vide la case quand la quantité tombe à 0; `Vider()` efface tout au passage au niveau suivant) |
| Vie de l'ennemi pendant un combat | Non | BF-04 · BattleEnemyApplier (au début du combat, règle la vie maximale de HealthManager à partir de l'EnemyData reçu par BattleContext) | BF-04 · BattleController (lit la vie de l'ennemi et la passe à `BattleRules.NextState()` pour décider si le combat est gagné) | BF-04 · HealthManager (`TakeDamage()`, appelée par `BattleController.PlayerAttack()`) | BF-04 · HealthManager (`Die()` détruit l'ennemi quand sa vie atteint 0) |
| Ennemis déjà vaincus (`BattleContext.DefeatedEnemies`) | Non | BF-04 · BattleContext (liste vide créée au lancement du jeu par `ResetStatics()`) | BF-04 · BattleTrigger (`Start()` cache un ennemi dont l'identifiant est dans la liste quand le niveau se recharge) | BF-04 · BattleController (`EndBattle()` ajoute l'identifiant de l'ennemi quand le combat est gagné) | — : un ennemi vaincu ne revient jamais pendant la partie; la liste n'est vidée qu'au relancement du jeu (`BattleContext.ResetStatics()`) |

## 2. Mes classes et leur couche

| Classe | Couche | Rôle en une phrase |
|---|---|---|
| BattleTrigger | Logique | Détecte le contact entre le joueur et un ennemi sur la carte et lance le combat. |
| BattleContext | Logique | Transmet l'ennemi, le thème et la position de retour de la carte à la scène de combat. |
| BattleController | Logique | Déroule le combat au tour par tour et joue les animations, les sons et les effets du combat. |
| BattleRules | Logique | Décide de l'état suivant du combat à partir de la vie du joueur et de l'ennemi. |
| BattleState | Logique | Énumère les états possibles d'un combat (tour du joueur, tour de l'ennemi, victoire, défaite). |
| EnemyPatrol | Logique | Fait patrouiller un ennemi entre ses points de passage. |
| WaypointCycle | Logique | Calcule l'ordre des points de passage d'une patrouille (boucle ou aller-retour). |
| Inventory | Logique | Applique les règles de l'inventaire : 5 cases, empilement, ajout et retrait d'objets. |
| InventorySlot (classe proposée) | Logique | Représente une case de l'inventaire : un objet et sa quantité. |
| ItemPickup (classe proposée) | Logique | Ajoute à l'inventaire l'objet ramassé par le joueur sur la carte. |
| BattleMenu | Présentation | Affiche les choix du combat et lit les touches du joueur. |
| BattleThemeApplier | Présentation | Applique le fond et l'animation du joueur du thème de combat reçu. |
| BattleEnemyApplier | Présentation | Applique le sprite et la vie de l'ennemi reçu au début du combat. |
| InventoryBar (classe proposée) | Présentation | Affiche les icônes et les quantités des 5 cases de l'inventaire. |
| MiniMap | Présentation | Ouvre et ferme la carte et place l'icône du joueur sur sa planète. |
| EnemyData | Données | Contient les caractéristiques d'un ennemi (nom, sprite, vie, dégâts) dans un fichier d'asset. |
| BattleTheme | Données | Contient le fond et l'animation du joueur d'un niveau dans un fichier d'asset. |
| ItemData (classe proposée) | Données | Contient les caractéristiques d'un objet (nom, icône, soin, taille de pile) dans un fichier d'asset. |

## 3. Constats SOLID

### C1 — BattleController · SRP · Violé
- Ce que montre le diagramme : BattleController a des attributs de règles du jeu (`attackDamage`, `fallbackEnemyDamage`, `_state : BattleState`) et des attributs de présentation (`playerAnimator : Animator`, `damageDelay`, `attackDuration`), et ses méthodes `PlayerAttack()` et `EnemyTurn()` font les deux : elles appliquent les dégâts et elles déclenchent les animations, les sons et les effets.
- Pourquoi c'est violé : son rôle se décrit avec un « et » (déroule le combat **et** joue les animations, les sons et les effets). Changer une animation ou un son oblige à modifier la classe qui contient les règles du tour par tour, et les deux sont mêlés dans les mêmes méthodes.
- Proposition : créer une classe BattleView (Présentation) qui reçoit `playerAnimator`, les sons et les effets, avec des méthodes comme `PlayPlayerAttack()` et `PlayEnemyAttack()`. BattleController la reçoit par un champ assigné dans l'Inspector (association) et garde seulement les règles : `PlayerTurn()`, `AdvanceTurn()`, `EnemyTurn()`, `EndBattle()`, avec `attackDamage` et `_state`.
- BF touchés : BF-04, BF-11
- Issue : #..

### C2 — BattleController · OCP · Violé
- Ce que montre le diagramme : `PlayerTurn(index : int)` reçoit le numéro de l'option choisie dans BattleMenu (`optionNames : string[]`) et traite toutes les actions du joueur (attaquer, soigner, fuir) dans la même méthode.
- Pourquoi c'est violé : ajouter une nouvelle action (par exemple « Défendre » ou « Utiliser un objet ») oblige à modifier `PlayerTurn()`, qui fonctionne déjà pour les trois autres actions, et à décaler les numéros d'options.
- Proposition : créer une classe parente BattleAction avec une méthode `Execute()`, et une classe enfant par action (AttackAction, HealAction, FleeAction). BattleController garde une liste d'actions et appelle `Execute()` sur celle choisie. Ajouter une action = ajouter une classe enfant, sans toucher à `PlayerTurn()`.
- BF touchés : BF-04, BF-11
- Issue : #..

### C3 — EnemyData et BattleTheme · OCP · Respecté
- Ce que montre le diagramme : BattleTrigger a une association vers EnemyData (`-enemyData`) et vers BattleTheme (`-theme`), et BattleEnemyApplier et BattleThemeApplier lisent ces classes. Aucune classe n'a d'attribut de type énumération pour le type d'ennemi ou de niveau.
- Pourquoi c'est respecté : un nouvel ennemi ou un nouveau thème de niveau se crée en ajoutant un nouvel asset EnemyData ou BattleTheme et en le glissant dans l'Inspector. Aucune méthode existante n'est modifiée : BattleEnemyApplier applique n'importe quel EnemyData de la même façon.
- BF touchés : BF-04

### C4 — BattleController · DIP · Respecté
- Ce que montre le diagramme : BattleController a des associations vers HealthManager (`-player`, `-enemy`) et vers BattleMenu (`-menu`), assignées dans l'Inspector. Il n'a aucune méthode qui lit ou écrit un fichier ou PlayerPrefs; les données de l'ennemi lui arrivent par BattleContext et BattleEnemyApplier.
- Pourquoi c'est respecté : BattleController décide quoi faire pendant le combat, mais ne sait pas d'où viennent les données de l'ennemi. Si les caractéristiques de l'ennemi passaient d'un asset EnemyData à un fichier JSON, seule la classe qui charge EnemyData changerait, pas BattleController.
- BF touchés : BF-04
