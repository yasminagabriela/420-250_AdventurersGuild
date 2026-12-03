# Conception — Maliha

BF dont je suis responsable : BF-07 (mettre le jeu en pause et reprendre la partie), BF-08 (écran de victoire)

## 1. Matrice CRUD de mes données

| Donnée | Persistante? | C · Créer | R · Lire | U · Modifier | D · Supprimer |
|---|---|---|---|---|---|
| Jeu en pause (`isPaused`) | Non | BF-07 · PauseManager (`isPaused` vaut false au chargement de la scène) | BF-07 · PauseManager (`Update()` lit `isPaused` quand le joueur appuie sur Échap, puis appelle `Pause()` ou `Resume()`) | BF-07 · PauseManager (`Pause()` met true, `Resume()` met false) | — : la valeur n'est jamais supprimée; elle disparaît quand la scène est déchargée |
| Victoire déjà déclenchée (`hasWon`) | Non | BF-08 · EnemiesAndKeysWin (`hasWon` vaut false au chargement de la scène) | BF-08 · EnemiesAndKeysWin (`Update()` lit `hasWon` pour ne pas déclencher la victoire deux fois) | BF-08 · EnemiesAndKeysWin (`Update()` met true, puis appelle `VictoryManager.Victory()` quand il n'y a plus ni ennemis ni clés) | — : la valeur n'est jamais supprimée; elle redevient false quand la scène est rechargée (`VictoryManager.RestartGame()`) |
| Niveau débloqué (`UnlockedLevel`, dans PlayerPrefs) | Oui | BF-08 · LevelProgress (classe proposée), `Unlock()` enregistre le niveau 2 à la première victoire; elle est appelée par `VictoryManager.Victory()` | BF-08 · LevelProgress (classe proposée), `IsUnlocked()` lue par le menu principal pour ouvrir ou fermer les niveaux | BF-08 · LevelProgress (classe proposée), `Unlock()` enregistre le niveau suivant à chaque victoire | — : aucun de mes BF ne le supprime; `ResetProgress()` existe, mais le bouton du menu principal l'appelle |

## 2. Mes classes et leur couche

| Classe | Couche | Rôle en une phrase |
|---|---|---|
| PauseManager | Présentation | Affiche le panneau de pause et lit la touche Échap pour mettre le jeu en pause ou le reprendre. |
| VictoryManager | Présentation | Affiche l'écran de victoire, débloque le niveau suivant et remet la partie à zéro. |
| EnemiesAndKeysWin | Logique | Décide que le niveau est gagné quand il n'y a plus ni ennemis ni clés. |
| LevelProgress (classe proposée) | Données | Enregistre et lit le niveau débloqué dans PlayerPrefs. |

## 3. Constats SOLID

### C1 — VictoryManager · SRP · Violé
- Ce que montre le diagramme : VictoryManager a les attributs `VictoryText`, `restartButton` et `nextButton` (l'affichage), et les méthodes `Victory()`, `RestartGame()` et `NextLevel()`. Le code de `RestartGame()` remet à zéro l'inventaire (`Inventory.Vider()`), `NPCInteraction.ResetProgress()`, `IntroManager.introOver` et `BattleContext`.
- Pourquoi c'est violé : le rôle de la classe se décrit avec un « et » (affiche l'écran de victoire **et** remet la partie à zéro). Ajouter une donnée à réinitialiser oblige à modifier `RestartGame()` dans la classe d'affichage. La même remise à zéro est aussi dans `PauseManager.GoToMainMenu()` : elle est écrite deux fois.
- Proposition : créer une classe GameReset (Logique) avec une méthode `ReinitialiserPartie(): void`, qui contient toute la remise à zéro. VictoryManager et PauseManager la reçoivent par un champ assigné dans l'Inspector (association) et l'appellent depuis `RestartGame()` et `GoToMainMenu()`. VictoryManager garde l'affichage : `Victory()`, `NextLevel()` et ses boutons.
- BF touchés : BF-08, BF-07
- Issue : #63

### C2 — EnemiesAndKeysWin · OCP · Respecté
- Ce que montre le diagramme : EnemiesAndKeysWin a un attribut `hasWon: bool` et une association `victoryManager` vers VictoryManager. Aucun attribut de type énumération n'indique le type de niveau, et elle appelle seulement `Victory()`.
- Pourquoi c'est respecté : un nouveau niveau avec une autre condition de victoire (par exemple vaincre un boss) s'ajoute avec un nouveau script qui appelle `Victory()` sur le même VictoryManager. Ni EnemiesAndKeysWin ni `Victory()` ne sont modifiés.
- BF touchés : BF-08

### C3 — VictoryManager · DIP · Violé
- Ce que montre le diagramme : `Victory()` n'a aucune association vers une classe de la couche données. Pourtant, dans le code, `Victory()` appelle `LevelProgress.CompleteCurrentLevel()`, une classe statique qui écrit dans PlayerPrefs.
- Pourquoi c'est violé : VictoryManager (Présentation) fait lui-même un travail de la couche Données : il déclenche l'enregistrement de la progression. Si la sauvegarde passe de PlayerPrefs à un fichier JSON, il faut revoir le code de VictoryManager. Comme LevelProgress est statique, on ne peut pas la recevoir dans l'Inspector.
- Proposition : transformer LevelProgress en un composant GestionnaireProgression (Données), avec `Unlock(level: int): void` et `IsUnlocked(level: int): bool`. VictoryManager le reçoit par un champ `[SerializeField]` assigné dans l'Inspector (association de VictoryManager vers GestionnaireProgression) et appelle `Unlock()` dans `Victory()`. Le menu principal le reçoit de la même façon.
- BF touchés : BF-08
- Issue : #64
