# Analyse de l'Accessibilité - Pomodoro Timer

Ce prompt guide l'analyse complète de l'accessibilité (a11y) du frontend Vue 3 du projet Pomodoro Timer selon les standards WCAG 2.1 niveau AA.

---

## 🎯 Objectif

Garantir que l'application Pomodoro Timer est accessible à tous les utilisateurs, incluant :
- **Déficiences visuelles** : Cécité, basse vision, daltonisme
- **Déficiences motrices** : Navigation clavier uniquement, tremblements
- **Déficiences auditives** : Surdité, malentendance (notifications sonores)
- **Déficiences cognitives** : Troubles de l'attention, dyslexie

**Standard visé** : WCAG 2.1 Niveau AA (requis pour accessibilité légale dans UE/USA)

---

## 📋 Checklist WCAG 2.1 - Niveau AA

### 1️⃣ Perceivable (Perceptible)

#### 1.1 Alternatives Textuelles

**Critère 1.1.1** : Contenu Non Textuel (Niveau A)

**Vérifier :**
- [ ] **Images décoratives** : `alt=""` ou `role="presentation"`
  ```vue
  <!-- ✅ BON : Image décorative -->
  <img src="/decorations/pattern.svg" alt="" />
  
  <!-- ❌ MAUVAIS : alt manquant -->
  <img src="/decorations/pattern.svg" />
  ```

- [ ] **Images informatives** : `alt` descriptif
  ```vue
  <!-- ✅ BON : Description claire -->
  <img src="/icons/timer.svg" alt="Minuteur de 25 minutes en cours" />
  
  <!-- ❌ MAUVAIS : alt vague -->
  <img src="/icons/timer.svg" alt="icon" />
  ```

- [ ] **Icônes fonctionnelles** : `aria-label` sur bouton parent
  ```vue
  <!-- ✅ BON : aria-label explicite -->
  <button aria-label="Démarrer le minuteur">
    <PlayIcon />
  </button>
  
  <!-- ❌ MAUVAIS : Pas de label -->
  <button>
    <PlayIcon />
  </button>
  ```

- [ ] **SVG inlines** : `<title>` ou `aria-label`
  ```vue
  <!-- ✅ BON : SVG accessible -->
  <svg role="img" aria-label="Session complétée avec succès">
    <title>Session complétée avec succès</title>
    <!-- ... -->
  </svg>
  ```

**Commandes d'audit :**
```bash
cd frontend/src
# Rechercher images sans alt
grep -r "<img" --include="*.vue" | grep -v "alt="

# Rechercher boutons icons sans label
grep -r "<button" --include="*.vue" -A2 | grep -v "aria-label\|>.*</button>"
```

---

#### 1.2 Médias Temporels

**Critère 1.2.1** : Audio et Vidéo (Niveau A)

**Vérifier :**
- [ ] **Notifications sonores** : Alternative visuelle obligatoire
  ```typescript
  // ✅ BON : Son + toast visuel
  function notifySessionComplete() {
    playSound('/sounds/ding.mp3')
    showToast('Session terminée ! 🎉', { type: 'success' })
  }
  
  // ❌ MAUVAIS : Son uniquement
  function notifySessionComplete() {
    playSound('/sounds/ding.mp3')
  }
  ```

- [ ] **Sous-titres** : Si vidéo d'onboarding (future)
- [ ] **Transcription** : Si podcast/audio (hors scope actuel)

---

#### 1.3 Adaptable

**Critère 1.3.1** : Info et Relations (Niveau A)

**Vérifier :**
- [ ] **Structure sémantique** : Headings `<h1>`, `<h2>`, etc.
  ```vue
  <!-- ✅ BON : Hiérarchie claire -->
  <template>
    <main>
      <h1>Pomodoro Timer</h1>
      
      <section>
        <h2>Session en cours</h2>
        <!-- Contenu -->
      </section>
      
      <section>
        <h2>Statistiques du jour</h2>
        <!-- Contenu -->
      </section>
    </main>
  </template>
  
  <!-- ❌ MAUVAIS : div soup sans structure -->
  <template>
    <div class="text-4xl font-bold">Pomodoro Timer</div>
    <div class="text-2xl">Session en cours</div>
  ```

- [ ] **Landmarks ARIA** : `<main>`, `<nav>`, `<aside>`, `<footer>`
  ```vue
  <!-- ✅ BON : Landmarks clairs -->
  <template>
    <nav aria-label="Navigation principale">
      <RouterLink to="/">Accueil</RouterLink>
      <RouterLink to="/profile">Profil</RouterLink>
    </nav>
    
    <main>
      <RouterView />
    </main>
  </template>
  ```

- [ ] **Listes sémantiques** : `<ul>`, `<ol>` pour listes
  ```vue
  <!-- ✅ BON : Liste sémantique -->
  <ul aria-label="Sessions récentes">
    <li v-for="session in sessions" :key="session.id">
      {{ session.name }}
    </li>
  </ul>
  
  <!-- ❌ MAUVAIS : div répétitifs -->
  <div v-for="session in sessions" :key="session.id">
    {{ session.name }}
  </div>
  ```

**Critère 1.3.2** : Séquence Significative (Niveau A)

**Vérifier :**
- [ ] **Ordre DOM = ordre visuel** : Pas de `position: absolute` chaos
- [ ] **Flexbox/Grid** : `order` CSS cohérent avec lecture
- [ ] **Formulaires** : Labels avant/après inputs logiquement

---

#### 1.4 Distinguable

**Critère 1.4.1** : Utilisation de la Couleur (Niveau A)

**Vérifier :**
- [ ] **Pas de couleur seule** : Info transmise aussi par texte/icône
  ```vue
  <!-- ✅ BON : Couleur + icône + texte -->
  <div class="bg-red-100 border-red-500 text-red-700 p-4 rounded">
    <AlertIcon class="inline mr-2" />
    <strong>Erreur</strong> : Le PIN est incorrect
  </div>
  
  <!-- ❌ MAUVAIS : Couleur uniquement -->
  <div class="bg-red-100 p-4">
    Le PIN est incorrect
  </div>
  ```

- [ ] **États interactifs** : Hover + focus visibles
  ```vue
  <style scoped>
  .btn {
    /* ✅ BON : Hover + focus distincts */
    @apply bg-blue-500 hover:bg-blue-600;
    @apply focus:ring-2 focus:ring-blue-500 focus:outline-none;
  }
  </style>
  ```

**Critère 1.4.3** : Contraste Minimum (Niveau AA)

**Vérifier avec outils :**
- [ ] **Contraste 4.5:1** : Texte normal (< 18pt)
- [ ] **Contraste 3:1** : Texte large (>= 18pt ou bold >= 14pt)
- [ ] **Contraste composants** : Boutons, bordures input

**Palette Tailwind vérifiée :**
```vue
<!-- ✅ BON : Contrastes conformes -->
<div class="bg-white text-gray-900">Texte principal (21:1)</div>
<div class="bg-blue-500 text-white">Bouton (4.5:1)</div>
<div class="text-gray-600">Texte secondaire (4.6:1 sur blanc)</div>

<!-- ❌ MAUVAIS : Contraste insuffisant -->
<div class="bg-gray-100 text-gray-300">Texte illisible (1.8:1)</div>
```

**Outils de test :**
```bash
# Chrome DevTools : Lighthouse Accessibility audit
# Firefox : Accessibility Inspector (F12 → Accessibility)

# CLI : Pa11y
npm install -g pa11y
pa11y http://localhost:5000 --standard WCAG2AA

# Contrast checker
npm install -g color-contrast-checker
```

**Critère 1.4.4** : Redimensionnement du Texte (Niveau AA)

**Vérifier :**
- [ ] **Zoom 200%** : Tout lisible sans scroll horizontal
- [ ] **Unités relatives** : `rem`/`em` au lieu de `px`
  ```css
  /* ✅ BON : rem/em (scalable) */
  .title { font-size: 2rem; } /* 32px par défaut */
  .body { font-size: 1rem; }  /* 16px par défaut */
  
  /* ❌ MAUVAIS : px fixes */
  .title { font-size: 32px; }
  ```

- [ ] **Breakpoints responsive** : Mobile, tablet, desktop

**Test zoom :**
```typescript
// Test manuel :
// Chrome : Ctrl/Cmd + pour zoomer à 200%
// Vérifier que tout reste lisible et fonctionnel
```

**Critère 1.4.10** : Reflow (Niveau AA - WCAG 2.1)

**Vérifier :**
- [ ] **320px width** : Contenu accessible sans scroll horizontal
- [ ] **Mobile-first** : Design responsive par défaut
  ```vue
  <!-- ✅ BON : Classes responsive -->
  <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
    <!-- Cards adaptives -->
  </div>
  ```

**Critère 1.4.11** : Contraste Non-Textuel (Niveau AA - WCAG 2.1)

**Vérifier :**
- [ ] **Composants UI 3:1** : Bordures input, focus indicators
- [ ] **Graphiques 3:1** : Barres statistiques, progress bars
  ```vue
  <!-- ✅ BON : Bordure visible (3:1) -->
  <input class="border-2 border-gray-400 focus:border-blue-500" />
  
  <!-- ❌ MAUVAIS : Bordure trop légère -->
  <input class="border border-gray-200" />
  ```

---

### 2️⃣ Operable (Utilisable)

#### 2.1 Accessible au Clavier

**Critère 2.1.1** : Clavier (Niveau A)

**Vérifier :**
- [ ] **Toutes fonctions au clavier** : Pas de souris obligatoire
- [ ] **Tab navigation** : Ordre logique
- [ ] **Raccourcis clavier** : Pause (Space), Stop (Escape), etc.
  ```vue
  <script setup lang="ts">
  import { onMounted, onUnmounted } from 'vue'
  
  function handleKeyDown(event: KeyboardEvent) {
    if (event.code === 'Space' && !isInputFocused()) {
      event.preventDefault()
      toggleTimer()
    }
    if (event.code === 'Escape') {
      stopTimer()
    }
  }
  
  onMounted(() => {
    window.addEventListener('keydown', handleKeyDown)
  })
  
  onUnmounted(() => {
    window.removeEventListener('keydown', handleKeyDown)
  })
  </script>
  ```

- [ ] **Skip links** : Passer navigation
  ```vue
  <!-- ✅ BON : Skip to content -->
  <template>
    <a href="#main-content" class="skip-link">
      Aller au contenu principal
    </a>
    
    <nav><!-- Navigation --></nav>
    
    <main id="main-content">
      <!-- Contenu -->
    </main>
  </template>
  
  <style scoped>
  .skip-link {
    position: absolute;
    top: -40px;
    left: 0;
    background: #000;
    color: #fff;
    padding: 8px;
    z-index: 100;
  }
  
  .skip-link:focus {
    top: 0;
  }
  </style>
  ```

**Critère 2.1.2** : Pas de Piège au Clavier (Niveau A)

**Vérifier :**
- [ ] **Modals** : Fermeture au clavier (Escape, Tab circulaire)
- [ ] **Focus trap** : Tab reste dans modal active
  ```vue
  <script setup lang="ts">
  import { useFocusTrap } from '@vueuse/integrations/useFocusTrap'
  
  const modalRef = ref<HTMLElement>()
  const { activate, deactivate } = useFocusTrap(modalRef)
  
  watch(isOpen, (open) => {
    if (open) activate()
    else deactivate()
  })
  </script>
  
  <template>
    <div v-if="isOpen" ref="modalRef" role="dialog" aria-modal="true">
      <!-- Contenu modal -->
      <button @click="close" aria-label="Fermer">×</button>
    </div>
  </template>
  ```

**Critère 2.1.4** : Raccourcis Clavier Caractère (Niveau A - WCAG 2.1)

**Vérifier :**
- [ ] **Désactivables** : User peut désactiver raccourcis
- [ ] **Modificateurs** : Utiliser Ctrl/Cmd+Key (éviter single keys)

---

#### 2.2 Délai Suffisant

**Critère 2.2.1** : Réglage du Délai (Niveau A)

**Vérifier :**
- [ ] **Timer personnalisable** : User choisit durées
  ```typescript
  // ✅ BON : Settings customisables
  interface UserSettings {
    workDuration: number // 1-120 minutes
    shortBreakDuration: number
    longBreakDuration: number
  }
  ```

- [ ] **Pas de timeout session** : Ou très long (30 jours JWT OK)
- [ ] **Pause disponible** : User peut mettre en pause

**Critère 2.2.2** : Mettre en Pause, Arrêter, Masquer (Niveau A)

**Vérifier :**
- [ ] **Pause timer** : Bouton pause visible
- [ ] **Stop timer** : Bouton stop/annuler
- [ ] **Animations contrôlables** : Respect `prefers-reduced-motion`
  ```vue
  <style scoped>
  .progress-bar {
    transition: width 1s ease-in-out;
  }
  
  /* ✅ BON : Respect préférence motion */
  @media (prefers-reduced-motion: reduce) {
    .progress-bar {
      transition: none;
    }
  }
  </style>
  ```

---

#### 2.3 Crises et Réactions Physiques

**Critère 2.3.1** : Pas de Flash (Niveau A)

**Vérifier :**
- [ ] **Pas de clignotements > 3/sec** : Attention animations
- [ ] **Pas d'animations agressives** : Éviter strobes

---

#### 2.4 Navigable

**Critère 2.4.1** : Contourner les Blocs (Niveau A)

**Vérifier :**
- [ ] **Skip links** : Navigation bypassable (voir 2.1.1)

**Critère 2.4.2** : Titre de Page (Niveau A)

**Vérifier :**
- [ ] **`<title>` descriptifs** : Unique par page
  ```typescript
  // router/index.ts
  router.afterEach((to) => {
    const baseTitle = 'Pomodoro Timer'
    document.title = to.meta.title 
      ? `${to.meta.title} - ${baseTitle}` 
      : baseTitle
  })
  
  // Routes
  {
    path: '/profile',
    component: ProfileView,
    meta: { title: 'Mon Profil' } // ✅ BON
  }
  ```

**Critère 2.4.3** : Ordre de Focus (Niveau A)

**Vérifier :**
- [ ] **Ordre DOM logique** : Pas de `tabindex` > 0
  ```vue
  <!-- ✅ BON : tabindex naturel -->
  <button>Démarrer</button>
  <button>Pause</button>
  <button>Stop</button>
  
  <!-- ❌ MAUVAIS : tabindex forcé -->
  <button tabindex="3">Démarrer</button>
  <button tabindex="1">Pause</button>
  <button tabindex="2">Stop</button>
  ```

**Critère 2.4.4** : Fonction du Lien (Niveau A)

**Vérifier :**
- [ ] **Liens descriptifs** : Pas de "cliquez ici"
  ```vue
  <!-- ✅ BON : Descriptif -->
  <RouterLink to="/settings">Modifier mes paramètres</RouterLink>
  
  <!-- ❌ MAUVAIS : Vague -->
  <RouterLink to="/settings">cliquer ici</RouterLink>
  ```

**Critère 2.4.7** : Focus Visible (Niveau AA)

**Vérifier :**
- [ ] **Indicateur focus** : Visible sur tous interactifs
  ```css
  /* ✅ BON : Focus visible partout */
  button:focus, a:focus, input:focus {
    @apply ring-2 ring-blue-500 ring-offset-2 outline-none;
  }
  
  /* ❌ MAUVAIS : outline: none sans alternative */
  * {
    outline: none;
  }
  ```

---

#### 2.5 Modalités d'Entrée (WCAG 2.1)

**Critère 2.5.1** : Gestes de Pointeur (Niveau A)

**Vérifier :**
- [ ] **Pas de gestures complexes** : Simple clicks/taps uniquement
- [ ] **Alternative keyboard** : Toutes actions au clavier

**Critère 2.5.2** : Annulation de Pointeur (Niveau A)

**Vérifier :**
- [ ] **Click up (pas down)** : Event `@click` (pas `@mousedown`)
  ```vue
  <!-- ✅ BON : click event (annulable) -->
  <button @click="startTimer">Démarrer</button>
  
  <!-- ❌ MAUVAIS : mousedown (non annulable) -->
  <button @mousedown="startTimer">Démarrer</button>
  ```

**Critère 2.5.3** : Label dans le Nom (Niveau A)

**Vérifier :**
- [ ] **Texte visible = aria-label** : Cohérence
  ```vue
  <!-- ✅ BON : aria-label matche texte -->
  <button aria-label="Démarrer le timer">
    Démarrer
  </button>
  
  <!-- ❌ MAUVAIS : Incohérence -->
  <button aria-label="Start">
    Démarrer
  </button>
  ```

**Critère 2.5.4** : Actionnement par le Mouvement (Niveau A)

**Vérifier :**
- [ ] **Pas d'actions shake/tilt** : Hors scope (pas d'accéléromètre)

---

### 3️⃣ Understandable (Compréhensible)

#### 3.1 Lisible

**Critère 3.1.1** : Langue de la Page (Niveau A)

**Vérifier :**
- [ ] **`<html lang="fr">`** : Attribut langue défini
  ```html
  <!-- index.html -->
  <!DOCTYPE html>
  <html lang="fr"> <!-- ✅ BON -->
    <head>
      <meta charset="UTF-8">
      <title>Pomodoro Timer</title>
    </head>
  </html>
  ```

**Critère 3.1.2** : Langue d'un Passage (Niveau AA)

**Vérifier :**
- [ ] **Changements de langue** : `lang` si mélange français/anglais
  ```vue
  <!-- ✅ BON si citation anglaise -->
  <blockquote lang="en">
    "The Pomodoro Technique is a time management method"
  </blockquote>
  ```

---

#### 3.2 Prévisible

**Critère 3.2.1** : Au Focus (Niveau A)

**Vérifier :**
- [ ] **Pas de changement automatique** : Focus ne trigger pas navigation
  ```vue
  <!-- ✅ BON : Focus n'active rien -->
  <input @focus="highlightField" /> <!-- OK -->
  
  <!-- ❌ MAUVAIS : Focus trigger submit -->
  <input @focus="submitForm" /> <!-- INTERDIT -->
  ```

**Critère 3.2.2** : À la Saisie (Niveau A)

**Vérifier :**
- [ ] **Pas de soumission auto** : User contrôle submit
  ```vue
  <!-- ✅ BON : Submit explicite -->
  <form @submit.prevent="handleLogin">
    <input v-model="username" />
    <button type="submit">Se connecter</button>
  </form>
  
  <!-- ❌ MAUVAIS : onChange auto-submit -->
  <input @input="submitForm" />
  ```

**Critère 3.2.3** : Navigation Cohérente (Niveau AA)

**Vérifier :**
- [ ] **Navigation identique** : Menu même position toutes pages
- [ ] **Ordre liens constant** : Accueil → Profil → Paramètres

**Critère 3.2.4** : Identification Cohérente (Niveau AA)

**Vérifier :**
- [ ] **Icônes cohérentes** : Même icône = même fonction
- [ ] **Wording cohérent** : "Se connecter" pas "Login" ailleurs

---

#### 3.3 Assistance à la Saisie

**Critère 3.3.1** : Identification des Erreurs (Niveau A)

**Vérifier :**
- [ ] **Messages d'erreur clairs** : Quelle erreur, où
  ```vue
  <!-- ✅ BON : Message explicite -->
  <div v-if="error" class="text-red-600" role="alert">
    <strong>Erreur</strong> : Le PIN doit contenir exactement 6 chiffres.
  </div>
  
  <!-- ❌ MAUVAIS : Message vague -->
  <div v-if="error">Erreur</div>
  ```

- [ ] **`role="alert"`** : Annonce lecteur écran
- [ ] **`aria-invalid="true"`** : Sur input en erreur
  ```vue
  <input
    v-model="pin"
    :aria-invalid="!isPinValid"
    aria-describedby="pin-error"
  />
  <p id="pin-error" v-if="!isPinValid" class="text-red-600">
    Le PIN doit contenir 6 chiffres
  </p>
  ```

**Critère 3.3.2** : Étiquettes ou Instructions (Niveau A)

**Vérifier :**
- [ ] **Labels visibles** : Pas uniquement placeholders
  ```vue
  <!-- ✅ BON : Label + placeholder -->
  <label for="username">Nom d'utilisateur</label>
  <input
    id="username"
    v-model="username"
    placeholder="Ex: john_doe"
  />
  
  <!-- ❌ MAUVAIS : Placeholder uniquement -->
  <input v-model="username" placeholder="Nom d'utilisateur" />
  ```

- [ ] **Instructions claires** : Format attendu
  ```vue
  <label for="pin">
    Code PIN
    <span class="text-sm text-gray-600">(6 chiffres)</span>
  </label>
  <input
    id="pin"
    v-model="pin"
    type="password"
    inputmode="numeric"
    maxlength="6"
    aria-describedby="pin-help"
  />
  <p id="pin-help" class="text-sm text-gray-600">
    Saisissez un code PIN de 6 chiffres numériques
  </p>
  ```

**Critère 3.3.3** : Suggestion après une Erreur (Niveau AA)

**Vérifier :**
- [ ] **Corrections suggérées** : Comment fixer erreur
  ```vue
  <!-- ✅ BON : Suggestion de correction -->
  <div v-if="error" role="alert">
    <p class="text-red-600">Le PIN est incorrect.</p>
    <p class="text-sm">Vérifiez que vous avez saisi les 6 chiffres corrects.</p>
  </div>
  ```

**Critère 3.3.4** : Prévention des Erreurs (Niveau AA)

**Vérifier :**
- [ ] **Confirmation actions destructives** : Delete account
  ```vue
  <script setup lang="ts">
  const confirmDelete = ref(false)
  
  async function deleteAccount() {
    if (!confirmDelete.value) {
      confirmDelete.value = true
      return
    }
    // Proceed with delete
  }
  </script>
  
  <template>
    <button @click="deleteAccount" class="btn-danger">
      {{ confirmDelete ? 'Confirmer la suppression' : 'Supprimer mon compte' }}
    </button>
    
    <p v-if="confirmDelete" class="text-orange-600">
      ⚠️ Cette action est irréversible. Cliquez à nouveau pour confirmer.
    </p>
  </template>
  ```

- [ ] **Validation inline** : Feedback immédiat
- [ ] **Prévention double submit** : Désactiver bouton après click

---

### 4️⃣ Robust (Robuste)

#### 4.1 Compatible

**Critère 4.1.1** : Analyse Syntaxique (Niveau A)

**Vérifier :**
- [ ] **HTML valide** : Pas d'IDs dupliqués, balises bien fermées
  ```bash
  # Validator W3C
  npm install -g html-validator-cli
  html-validator --file=dist/index.html
  ```

**Critère 4.1.2** : Nom, Rôle et Valeur (Niveau A)

**Vérifier :**
- [ ] **Rôles ARIA appropriés** : Boutons, dialogs, alerts
  ```vue
  <!-- ✅ BON : Rôles explicites -->
  <button role="button" aria-label="Démarrer">Start</button>
  <div role="alert">Erreur de connexion</div>
  <div role="dialog" aria-modal="true">
    <!-- Modal content -->
  </div>
  
  <!-- ℹ️ role="button" implicite sur <button>, optionnel mais OK -->
  ```

- [ ] **États ARIA dynamiques** : `aria-expanded`, `aria-pressed`
  ```vue
  <button
    @click="toggle"
    :aria-expanded="isOpen"
    aria-controls="settings-panel"
  >
    Paramètres
  </button>
  
  <div id="settings-panel" :hidden="!isOpen">
    <!-- Settings -->
  </div>
  ```

**Critère 4.1.3** : Messages de Statut (Niveau AA - WCAG 2.1)

**Vérifier :**
- [ ] **Live regions** : Annonces dynamiques
  ```vue
  <!-- ✅ BON : aria-live pour updates -->
  <div aria-live="polite" aria-atomic="true">
    {{ remainingTime }} restantes
  </div>
  
  <!-- Toasts avec role="status" ou role="alert" -->
  <div role="status" aria-live="polite">
    Session démarrée avec succès
  </div>
  
  <div role="alert" aria-live="assertive">
    ⚠️ Erreur critique !
  </div>
  ```

---

## 🛠️ Outils de Test Accessibilité

### Tests Automatisés

#### 1. Lighthouse (Chrome DevTools)
```bash
# CLI
npm install -g lighthouse
lighthouse http://localhost:5000 --only-categories=accessibility --view
```

#### 2. Axe DevTools (Extension)
- **Chrome** : [axe DevTools](https://chrome.google.com/webstore/detail/axe-devtools)
- **Firefox** : [axe DevTools](https://addons.mozilla.org/en-US/firefox/addon/axe-devtools/)

#### 3. Pa11y (CI/CD)
```bash
npm install -g pa11y
pa11y http://localhost:5000 --standard WCAG2AA --reporter json > a11y-report.json
```

#### 4. ESLint Plugin
```bash
npm install --save-dev eslint-plugin-vuejs-accessibility
```

```javascript
// .eslintrc.js
module.exports = {
  plugins: ['vuejs-accessibility'],
  extends: ['plugin:vuejs-accessibility/recommended']
}
```

---

### Tests Manuels

#### 1. Navigation Clavier
**Procédure :**
1. Débrancher souris (ou ne pas l'utiliser)
2. Naviguer avec **Tab** (forward) et **Shift+Tab** (backward)
3. Activer avec **Enter** ou **Space**
4. Vérifier focus visible partout
5. Vérifier aucun piège (modal closeable avec Escape)

**Checklist :**
- [ ] Tous boutons accessibles au Tab
- [ ] Focus visible sur tous éléments
- [ ] Ordre logique de navigation
- [ ] Pas de piège clavier (modals, dropdowns)
- [ ] Raccourcis clavier fonctionnels (Space, Escape)

#### 2. Lecteur d'Écran

**Windows :** NVDA (gratuit)
```bash
# Télécharger : https://www.nvaccess.org/download/
# Raccourci : NVDA + Ctrl pour stop/start speech
```

**macOS :** VoiceOver (intégré)
```bash
# Activer : Cmd + F5
# Naviguer : VO + flèches (VO = Ctrl + Option)
```

**Checklist :**
- [ ] Toutes images ont alt descriptif
- [ ] Boutons annoncent label et rôle
- [ ] Headings annoncés (H1, H2)
- [ ] Formulaires labels associés
- [ ] Erreurs annoncées (role="alert")
- [ ] Live regions fonctionnent (timer updates)

#### 3. Contraste Couleurs

**Outils :**
- **WebAIM Contrast Checker** : https://webaim.org/resources/contrastchecker/
- **Chrome DevTools** : Inspect → Accessibility → Contrast ratio
- **Figma Plugin** : Contrast (pour design)

**Vérifier :**
- [ ] Texte noir sur blanc : 21:1 ✅
- [ ] Texte gris foncé (gray-900) sur blanc : 19.6:1 ✅
- [ ] Texte gris moyen (gray-600) sur blanc : 4.6:1 ✅
- [ ] Bouton bleu (blue-500) texte blanc : 4.5:1 ✅
- [ ] Bordures inputs (gray-400) : 3:1 ✅

#### 4. Zoom & Responsive

**Procédure :**
1. Zoomer à 200% (Ctrl/Cmd +)
2. Vérifier lisibilité sans scroll horizontal
3. Tester mobile (320px width)
4. Vérifier tablette (768px)
5. Vérifier desktop (1920px)

**Checklist :**
- [ ] Texte lisible à 200% zoom
- [ ] Layout ne casse pas
- [ ] Pas de scroll horizontal forcé
- [ ] Boutons assez larges (44x44px touch target)
- [ ] Formulaires utilisables sur mobile

---

## 📊 Rapport d'Accessibilité

### Template Rapport

```markdown
# Rapport d'Accessibilité - Pomodoro Timer
**Date** : [DATE]  
**Version** : [VERSION]  
**Norme** : WCAG 2.1 Niveau AA

## Résumé Exécutif

| Critère | Total | Conformes | Non-conformes | N/A |
|---------|-------|-----------|---------------|-----|
| Niveau A | 30 | 28 | 2 | 0 |
| Niveau AA | 20 | 18 | 2 | 0 |
| **Total** | **50** | **46** | **4** | **0** |

**Score Conformité** : 92%

## Non-Conformités Identifiées

### 🔴 CRITIQUE : [Titre]
- **Critère WCAG** : [Ex: 1.1.1 - Contenu Non Textuel]
- **Niveau** : A
- **Localisation** : [HomeView.vue:45]
- **Description** : [Bouton sans label accessible]
- **Impact Utilisateur** : [Utilisateurs lecteur écran ne peuvent pas activer]
- **Remédiation** :
  ```vue
  <!-- Avant -->
  <button @click="start"><PlayIcon /></button>
  
  <!-- Après -->
  <button @click="start" aria-label="Démarrer le minuteur">
    <PlayIcon />
  </button>
  ```
- **Priorité** : Immédiat

### 🟠 HAUTE : [Titre]
...

### 🟡 MOYENNE : [Titre]
...

## Tests Effectués

### Tests Automatisés
- **Lighthouse** : Score 95/100
- **Axe DevTools** : 3 violations, 12 avertissements
- **Pa11y** : 4 erreurs, 8 warnings

### Tests Manuels
- **Navigation clavier** : ✅ Conforme
- **Lecteur écran (NVDA)** : ⚠️ 2 issues
- **Contraste couleurs** : ✅ Conforme
- **Zoom 200%** : ✅ Conforme
- **Responsive 320px** : ✅ Conforme

## Recommandations

### Immédiat (< 48h)
1. Ajouter `aria-label` sur tous boutons icônes
2. Corriger contraste texte gris clair (gray-300)

### Court terme (< 1 semaine)
1. Implémenter focus trap modals
2. Ajouter skip link navigation
3. Améliorer messages erreurs formulaires

### Moyen terme (< 1 mois)
1. Audit complet avec utilisateurs en situation de handicap
2. Documenter raccourcis clavier (help page)
3. Implémenter mode haut contraste

## Conclusion
[Synthèse de la conformité globale]
```

---

## ✅ Checklist Finale

- [ ] Toutes images ont alternatives textuelles
- [ ] Navigation 100% clavier fonctionnelle
- [ ] Contrastes conformes WCAG AA (4.5:1 / 3:1)
- [ ] Structure sémantique HTML (headings, landmarks)
- [ ] Formulaires labels associés
- [ ] États ARIA dynamiques (aria-live, aria-expanded)
- [ ] Messages erreurs clairs et annoncés
- [ ] Focus visible partout
- [ ] Responsive 320px sans scroll horizontal
- [ ] Zoom 200% fonctionnel
- [ ] Tests lecteur écran (NVDA/VoiceOver)
- [ ] Tests automatisés (Lighthouse, axe, Pa11y)
- [ ] Rapport accessibilité rédigé

---

**Note** : L'accessibilité est un processus continu. Tester régulièrement et impliquer des utilisateurs en situation de handicap pour feedback réel.
