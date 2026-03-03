# Feature: Suppression de compte

## 🎯 Nom et objectif de la fonctionnalité

**Nom** : Suppression de compte utilisateur

**Objectif** : Permettre à un utilisateur authentifié de supprimer définitivement son compte et toutes ses données associées, conformément au droit à l'oubli (RGPD).

**User Story** : En tant qu'utilisateur authentifié, je veux pouvoir supprimer mon compte afin que mes données personnelles soient définitivement effacées du système.

**Priorité** : 🔴 Critique — bloquante

---

## 📋 Description détaillée

L'utilisateur authentifié peut demander la suppression de son compte depuis la page **SettingsView**. Pour éviter toute suppression accidentelle, le système exige la saisie du **PIN à 6 chiffres** comme confirmation d'identité avant de procéder.

La suppression est **définitive et irréversible** : toutes les données liées à l'utilisateur sont supprimées en cascade (sessions pomodoro, paramètres utilisateur, compte).

Après la suppression, un message de confirmation est affiché puis l'utilisateur est déconnecté (suppression du token JWT du localStorage).

### Règles métier

- L'utilisateur doit être authentifié (JWT valide) pour accéder à cette fonctionnalité.
- Le PIN saisi doit correspondre au `pin_hash` stocké en base (vérification BCrypt).
- La suppression déclenche un `DELETE CASCADE` sur les tables `user_settings` et `pomodoro_sessions` via les contraintes FK existantes.
- Le compte doit exister en base au moment de la suppression (vérification par `userId` extrait du JWT).
- Aucune donnée ne doit subsister après suppression (hard delete, pas de soft delete).

### Contraintes

- Le PIN est requis pour confirmer — pas de suppression en un clic.
- L'endpoint ne doit pas révéler si un compte existe ou non à un utilisateur non authentifié (401 systématique sans JWT).
- Le token JWT côté client doit être invalidé localement après suppression (le backend reste stateless).

---

## 📥 Inputs / Paramètres attendus

### API

**Endpoint** : `DELETE /api/auth/account`

**Auth** : JWT Bearer requis

| Paramètre | Type | Requis | Description | Validation |
|-----------|------|--------|-------------|------------|
| `pin` | `string` | ✅ | PIN à 6 chiffres de confirmation | Regex `^\d{6}$` |

**Request Body** :
```json
{
  "pin": "123456"
}
```

**Headers** :
```
Authorization: Bearer <jwt-token>
```

### UI

| Champ | Type | Requis | Valeur par défaut | Contraintes |
|-------|------|--------|-------------------|-------------|
| PIN de confirmation | Input numérique | ✅ | Vide | 6 chiffres exactement |

---

## 📤 Outputs / Résultats attendus

### Réponse API

**Succès** (`200`) :
```json
{
  "message": "Account successfully deleted."
}
```

**Erreurs** :

| Status | Condition | Message |
|--------|-----------|---------|
| 400 | PIN manquant ou format invalide (pas 6 chiffres) | `"PIN must be exactly 6 digits."` |
| 401 | Token JWT absent, expiré ou invalide | `"Unauthorized"` |
| 401 | PIN ne correspond pas au hash en base | `"Invalid PIN."` |
| 404 | Utilisateur introuvable en base (compte déjà supprimé) | `"User not found."` |

### Comportement UI

1. L'utilisateur clique sur le bouton **"Supprimer mon compte"** (rouge, en bas de SettingsView).
2. Une modale de confirmation s'ouvre avec :
   - Un message d'avertissement : *"Cette action est irréversible. Toutes vos sessions et paramètres seront définitivement supprimés."*
   - Un champ de saisie du PIN.
   - Un bouton **"Confirmer la suppression"** (rouge, désactivé tant que le PIN n'a pas 6 chiffres).
   - Un bouton **"Annuler"**.
3. En cas de succès : la modale se ferme, un toast/message de confirmation s'affiche (*"Votre compte a été supprimé."*), puis redirection vers ProfileView en mode déconnecté après 2 secondes.
4. En cas d'erreur (mauvais PIN) : message d'erreur dans la modale, le champ PIN est vidé.
5. Loading state : le bouton affiche un spinner pendant l'appel API.

---

## 🔄 Étapes d'implémentation

### Backend

- [ ] Ajouter la méthode `DeleteAccountAsync(Guid userId, string pin)` dans `IAuthService`
- [ ] Implémenter dans `AuthService` :
  1. Récupérer l'utilisateur par `userId` (query Dapper)
  2. Vérifier le PIN avec `BCrypt.Net.BCrypt.Verify(pin, user.PinHash)`
  3. Supprimer l'utilisateur (`DELETE FROM users WHERE id = @UserId` — CASCADE gère le reste)
- [ ] Ajouter l'endpoint `DELETE /api/auth/account` dans `AuthController` avec `[Authorize]`
- [ ] Extraire le `userId` depuis les claims JWT (`User.FindFirst("userId")`)
- [ ] Valider le format du PIN (regex `^\d{6}$`) avant traitement

### Frontend

- [ ] Ajouter un bouton "Supprimer mon compte" dans `SettingsView.vue`
- [ ] Créer un composant modale de confirmation (`DeleteAccountModal.vue`)
- [ ] Ajouter la méthode `deleteAccount(pin: string)` dans `src/api/auth.ts`
- [ ] Ajouter l'action `deleteAccount` dans le store `auth.ts` (appel API + clear localStorage + reset state)
- [ ] Gérer les états : loading, erreur PIN invalide, succès avec redirection

### Base de données

- [ ] Aucune modification requise — les contraintes `ON DELETE CASCADE` sur `user_settings` et `pomodoro_sessions` sont déjà en place

### Tests

- [ ] Tests unitaires backend : `AuthService.DeleteAccountAsync`
- [ ] Test intégration : endpoint `DELETE /api/auth/account`
- [ ] Tests unitaires frontend : store action `deleteAccount`
- [ ] Test E2E : parcours complet suppression de compte

---

## 🧪 Critères d'acceptation

- [ ] Un utilisateur authentifié peut supprimer son compte en saisissant son PIN correct
- [ ] Après suppression, les tables `users`, `user_settings` et `pomodoro_sessions` ne contiennent plus aucune donnée liée à cet utilisateur
- [ ] Un PIN incorrect retourne une erreur 401 sans supprimer le compte
- [ ] Un utilisateur non authentifié reçoit un 401 en appelant l'endpoint
- [ ] Après suppression, le token JWT est supprimé du localStorage et l'utilisateur est redirigé en mode déconnecté
- [ ] Le bouton de confirmation est désactivé tant que le PIN n'a pas exactement 6 chiffres
- [ ] Un spinner est affiché pendant l'appel API
- [ ] L'action est irréversible — pas de mécanisme de récupération

### Cas limites à vérifier

- [ ] Tentative de suppression avec un token JWT expiré → 401
- [ ] Double appel de suppression (compte déjà supprimé) → 404
- [ ] PIN avec espaces ou caractères non numériques → 400
- [ ] Suppression d'un compte ayant 0 sessions → succès sans erreur CASCADE

---

## 📚 Dépendances et références

### Dépendances

- Authentification JWT fonctionnelle (`AuthController`, `AuthService`)
- Contraintes FK `ON DELETE CASCADE` sur `user_settings.user_id` et `pomodoro_sessions.user_id`
- Store Pinia `auth.ts` avec gestion du token et du state

### Références

- [Product Requirements](../../docs/product-requirements.md) — Section RGPD : *"Pas de endpoint DELETE /api/users/me"* (à implémenter)
- [Constitution](../../docs/constitution.md) — Section sécurité : validation à chaque boundary, BCrypt pour PINs
- [C# Instructions](../../.github/instructions/csharp.instructions.md) — Pattern service avec Dapper direct, pas de repository
- [Vue.js Instructions](../../.github/instructions/vuejs3.instructions.md) — Composition API, `<script setup>`, stores Pinia
