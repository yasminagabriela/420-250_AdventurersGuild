# Conception — Jaynelle

BF dont je suis responsable : BF-11 (niveau de vie du joueur), BF-12 (récompenses d'un coffre), BF-13 (affichage du joueur en guérison), BF-14 (son après une attaque du joueur), BF-15 (affichage du joueur en attaque)

## 1. Matrice CRUD de mes données

| Donnée | Persistante? | C · Créer | R · Lire | U · Modifier | D · Supprimer |
|---|---|---|---|---|---|
| Points de vie du joueur | Non | BF-11 · HealthManager (Awake(), initialise les PV) | BF-11 · HealthBar (Update(), lit les PV pour afficher le sprite) | BF-11 · HealthManager (TakeDamage() et Heal(), modifient les PV) | — : les PV ne sont pas supprimés pendant la partie; ils sont réinitialisés au début d'une nouvelle partie. |
| Items reçus des coffres | Non | BF-12 : Chest.Update() appelle Inventory.AjouterItem(reward). | BF-12 : Chest.Start() consulte Inventory.RamassesIds. | BF-12 : Chest.Update() ajoute le chestId à Inventory.RamassesIds. | — Le retrait des items de l'inventaire ne fait pas partie de ma BF. |

## 2. Mes classes et leur couche

| Classe | Couche | Rôle en une phrase |
|---|---|---|
| Health | Logique | Calcule les nouveaux points de vie après des dégâts ou des soins. |
| HealthManager | Logique | Initialise et gère les points de vie du joueur et conserve temporairement ses PV entre les scènes. |
| HealthBar | Présentation | Affiche les points de vie du joueur à l'aide de sprites correspondant à sa vie actuelle. |
| BattleController | Logique | Coordonne les actions du combat et appelle les méthodes de soins et de dégâts de HealthManager. |

## 3. Constats SOLID

### C1 — HealthManager · SRP · Violé
- Ce que montre le diagramme : HealthManager possède les méthodes Awake(), TakeDamage() et Heal(), ainsi que les attributs statiques savedHealth et savedLevel.
- Pourquoi c'est violé : HealthManager gère les points de vie du joueur, mais conserve également leur valeur entre les scènes à l'aide des attributs statiques savedHealth et savedLevel. Ces responsabilités peuvent changer indépendamment : les règles de gestion des PV peuvent évoluer sans que le mécanisme de conservation entre les scènes change, et inversement.
- Proposition : Créer une classe SauvegardeVie (Logique) qui conserve temporairement les PV et le niveau entre les scènes. HealthManager lui transmet les PV à conserver et récupère leur valeur lors de l'initialisation. Il conserve uniquement la gestion des dégâts et des soins.
- BF touchés : BF-11
Issue : #66

### C2 — Health · OCP · Respecté
- Ce que montre le diagramme : les méthodes statiques ApplyDamage() et Heal() reçoivent les valeurs nécessaires en paramètres pour calculer les nouveaux points de vie.
- Pourquoi c'est respecté : ajouter un nouveau personnage ne nécessite pas de modifier les méthodes ApplyDamage() et Heal(), puisque celles-ci reçoivent les valeurs nécessaires en paramètres et ne dépendent pas d'une classe de personnage particulière.
- Proposition : aucune modification nécessaire.
- BF touchés : BF-11

### C3 — HealthManager · DIP · Respecté
- Ce que montre le diagramme : HealthManager utilise les méthodes statiques Health.ApplyDamage() et Health.Heal() pour calculer les nouveaux points de vie. Il conserve temporairement les valeurs avec savedHealth et savedLevel, sans effectuer directement d'opérations de lecture ou d'écriture dans un fichier ou avec PlayerPrefs.
- Pourquoi c'est respecté : HealthManager ne réalise aucune opération de lecture ou d'écriture dans un système de sauvegarde appartenant à la couche Données. Il gère les points de vie directement en mémoire pendant l'exécution du jeu.
- Proposition : aucune modification nécessaire.
- BF touchés : BF-11
