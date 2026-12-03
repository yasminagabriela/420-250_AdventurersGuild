# Conception — Talyssa

BF dont je suis responsable : BF-17 (effet sonore à l'ouverture du coffre), BF-19 (déplacement du joueur case par case sur la carte)

## 1. Matrice CRUD de mes données

| Donnée | Persistante? | C · Créer | R · Lire | U · Modifier | D · Supprimer |
|---|---|---|---|---|---|
| Case du joueur sur la grille (`_cell`) | Non | BF-19 · PlayerController (`Awake()` calcule `_cell` à partir de la position de départ, ou de `BattleContext.PlayerReturnPosition` au retour d'un combat) | BF-19 · PlayerController (`Update()` passe `_cell` à `GridMovementRules.GetNextCell(_cell, direction)`) | BF-19 · PlayerController (`MoveTo(next)` fait `_cell = next` quand le joueur arrive sur la nouvelle case) | — : la case n'est jamais supprimée; elle disparaît quand la scène est déchargée et elle est recalculée par `Awake()` au prochain chargement |
| Coffre déjà ouvert (drapeau `chest:<scène>:<nom>` dans StoryFlags) | Non | BF-05 · TreasureChest (`Open()` appelle `StoryFlags.Set(OpenedFlag)` à la première ouverture) | BF-17 · TreasureChest (`CanInteract` lit `IsOpened` : un coffre déjà ouvert ne peut plus être ouvert, donc le son ne joue qu'une seule fois); BF-05 · TreasureChest (`ShowSprite()` lit `IsOpened` pour afficher le sprite ouvert au retour d'un combat) | — : un drapeau ne change jamais de valeur; il existe (coffre ouvert) ou il n'existe pas (coffre fermé) | BF-08 · StoryFlags (`OnSceneLoaded()` appelle `Clear()` quand le niveau recommence, par exemple après `VictoryManager.RestartGame()`; au retour d'un combat, les drapeaux sont gardés) |

## 2. Mes classes et leur couche

| Classe | Couche | Rôle en une phrase |
|---|---|---|
| PlayerController | Logique | Lit les touches **et** vérifie les cases marchables de la Tilemap **et** déplace le joueur case par case **et** anime et retourne son sprite. |
| GridMovementRules | Logique | Calcule la case suivante du joueur à partir de sa case actuelle, de la direction et d'une règle « case marchable » reçue. |
| WalkableMap (classe proposée) | Logique | Dit si une case de la carte est marchable, à partir de la Tilemap du sol et de la liste des tuiles marchables. |
| TreasureChest (classe proposée, version du niveau 4 de Chest) | Logique | Ouvre le coffre une seule fois et ajoute ses objets à l'inventaire **et** joue le son, l'effet de particules et le sprite d'ouverture. |
| StoryFlags (classe proposée) | Logique | Garde en mémoire, pendant la partie, les coffres déjà ouverts et les PNJ déjà rencontrés. |
| EffetsCoffre (classe proposée, voir C4) | Présentation | Joue le son, les particules et le sprite d'ouverture d'un coffre. |

## 3. Constats SOLID

### C1 — PlayerController · SRP · Violé
- Ce que montre le diagramme : PlayerController a des attributs de carte (`groundTilemap : Tilemap`, `walkableTiles : TileBase[]`, `feetOffset`) avec les méthodes `IsWalkable(cell)` et `CellToWorld(cell)`, des attributs d'affichage (`animator : Animator`, `spriteRenderer : SpriteRenderer`, `reverseFlipDirection : bool`) et la méthode de déplacement `MoveTo(next)`.
- Pourquoi c'est violé : son rôle se décrit avec trois « et » (carte, déplacement, affichage). Changer la façon de savoir si une case est marchable (par exemple ajouter une deuxième Tilemap d'obstacles) oblige à modifier la classe qui déplace le joueur. La même règle est d'ailleurs écrite deux fois : `WalkableMap.IsWalkable()` (niveau 4) reprend le code de `PlayerController.IsWalkable()`.
- Proposition : `IsWalkable()`, `CellToWorld()`, `groundTilemap` et `walkableTiles` partent dans WalkableMap (Logique), qui existe déjà dans le code du niveau 4. PlayerController reçoit WalkableMap par un champ `[SerializeField] private WalkableMap carte;` assigné dans l'Inspector (association de PlayerController vers WalkableMap) et crée ses règles avec `new GridMovementRules(carte.IsWalkable)`. PlayerController garde `ReadDirection()`, `Update()`, `MoveTo()`, `_cell` et `_isMoving`. Les animaux du niveau 4 (AnimalWander) utilisent la même WalkableMap : une seule règle pour tout le monde.
- BF touchés : BF-19
- Issue : #69

### C2 — PlayerController · OCP · Violé
- Ce que montre le diagramme : la méthode `ReadDirection() : Vector2Int` de PlayerController traite à elle seule toutes les touches de déplacement. Dans le code, elle teste une à une `wKey`, `upArrowKey`, `sKey`, `downArrowKey`, `aKey`, `leftArrowKey`, `dKey` et `rightArrowKey` du clavier.
- Pourquoi c'est violé : ajouter un nouveau moyen de se déplacer (une manette, ou les touches ZQSD d'un clavier français) oblige à modifier `ReadDirection()`, qui fonctionne déjà pour le clavier.
- Proposition : faire comme PlayerControllerMaliha, qui a déjà l'attribut `+ MoveAction : InputAction` dans le diagramme. PlayerController reçoit un champ `[SerializeField] private InputAction moveAction;` dont les touches sont listées dans l'Inspector (une table de touches), et `ReadDirection()` convertit seulement `moveAction.ReadValue<Vector2>()` en une direction de grille. Ajouter la manette = ajouter une liaison (binding) dans l'Inspector, sans toucher à `ReadDirection()`.
- BF touchés : BF-19
- Issue : #70

### C3 — GridMovementRules · DIP · Respecté
- Ce que montre le diagramme : GridMovementRules a un seul attribut, `_isWalkable : Func<Vector2Int, bool>`, et une seule méthode, `GetNextCell(current, direction)`. Elle n'a aucun attribut de type Tilemap ou TileBase. PlayerController a une association `- _rules` (1) vers GridMovementRules et lui donne la règle à sa création (`new GridMovementRules(IsWalkable)`).
- Pourquoi c'est respecté : GridMovementRules décide si le joueur avance ou reste sur place, mais ne sait pas d'où vient la carte. Elle ne fabrique pas son outil : on le lui donne. Si la carte passait d'une Tilemap à un niveau lu dans un fichier JSON, seule la classe qui fournit `_isWalkable` changerait, pas GridMovementRules. C'est aussi ce qui la rend testable sans scène : un test lui donne une simple fonction.
- BF touchés : BF-19

### C4 — TreasureChest (Chest dans le diagramme) · SRP · Violé
- Ce que montre le diagramme : Chest (prévue) a l'attribut `son : AudioSource` dans la même boîte que `estOuvert : bool`, `item : string` et la méthode `Ouvrir(inventaire : Inventory)`. Dans le code du niveau 4, TreasureChest a `openSound`, `volume`, `openEffect`, `closedSprite` et `openSprite`, et sa méthode `Open()` fait à la fois `StoryFlags.Set(OpenedFlag)` (règle : le coffre est ouvert) et `ShowSprite()`, `PlayOpenSound()` et `PlayOpenEffect()` (ce que le joueur voit et entend).
- Pourquoi c'est violé : son rôle se décrit avec un « et » (ouvre le coffre et ajoute les objets **et** joue le son et l'effet). Changer le son ou l'effet (BF-17) oblige à modifier la classe qui contient les règles d'ouverture et d'inventaire (BF-05), et les deux sont mêlés dans `Open()`.
- Proposition : créer une classe EffetsCoffre (Présentation) qui reçoit `openSound`, `volume`, `openEffect`, `closedSprite` et `openSprite`, avec les méthodes `JouerOuverture() : void` et `AfficherEtat(ouvert : bool) : void`. TreasureChest la reçoit par un champ `[SerializeField] private EffetsCoffre effets;` assigné dans l'Inspector (association de TreasureChest vers EffetsCoffre) et garde seulement `Interact()`, `Open()` (qui appelle `effets.JouerOuverture()`), `item` et `itemCount`.
- BF touchés : BF-17, BF-05
- Issue : #71
