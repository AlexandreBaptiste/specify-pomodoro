# 📜 Project Constitution — Pomodoro Timer

Foundational principles governing code quality, testing standards, user experience consistency, and performance requirements for the Pomodoro Timer application.

---

## 1. Code Quality Principles

### 1.1 Architecture Integrity

- **Layered separation is mandatory**: Controllers handle HTTP concerns only, Services contain business logic with direct Dapper queries, Models/DTOs represent data shapes. No repository pattern.
- **Dependency injection everywhere**: All services are registered via `IServiceCollection` and injected through constructors. Never instantiate services manually.
- **Interface-driven contracts**: Every service must implement a corresponding interface (`IAuthService`, `ISessionService`, etc.) to enable testability and substitution.

### 1.2 Naming & Conventions

- **Backend (C#)**: PascalCase for classes, methods, and properties. `camelCase` for local variables and parameters. Prefix interfaces with `I`. Use `async`/`Async` suffix on all asynchronous methods.
- **Frontend (TypeScript/Vue)**: PascalCase for components and types. `camelCase` for variables, functions, and store files. `SCREAMING_SNAKE_CASE` for constants. Suffix view components with `View`.
- **Database (SQL)**: `snake_case` for tables (plural) and columns. Prefix indexes with `idx_`, constraints with `chk_`/`fk_`/`uk_`/`df_`.

### 1.3 Security by Default

- **Parameterized queries only**: Every Dapper query must use named parameters (`@ParamName`). Raw string interpolation in SQL is forbidden.
- **Secrets in environment variables**: JWT secrets and connection strings must never appear in source code or committed configuration files.
- **Input validation at every boundary**: Validate at the controller level (model binding), service level (business rules), and database level (CHECK constraints).
- **PIN hashing**: BCrypt with a minimum work factor of 12. Never store or log plaintext PINs.

### 1.4 Error Handling

- **Consistent HTTP status codes**: `400` for validation failures, `401` for auth failures, `404` for missing resources, `500` for unhandled exceptions.
- **No exception swallowing**: Every `catch` block must either rethrow, log with context, or return a meaningful error response.
- **Structured error responses**: Return consistent error shapes (`{ message: string }`) so the frontend can reliably display user-facing messages.

### 1.5 Code Hygiene

- **No dead code**: Remove commented-out code, unused imports, and unreferenced methods before merging.
- **Single responsibility**: Each method should do one thing. If a method exceeds ~30 lines, consider extracting helper methods.
- **Const over let, let over var**: In TypeScript, prefer `const` for values that don't change. In C#, use `const` for compile-time constants and `readonly` for runtime constants.

---

## 2. Testing Standards

### 2.1 Coverage Requirements

| Layer | Minimum Coverage | Framework | Focus Areas |
|-------|-----------------|-----------|-------------|
| **Backend Services** | 80% line coverage | xUnit + Moq + FluentAssertions | Business logic, validation, edge cases |
| **Backend Integration** | Critical paths | Microsoft.AspNetCore.Mvc.Testing | Auth flow, CRUD endpoints, error responses |
| **Frontend Stores** | 80% line coverage | Vitest + Vue Test Utils | State mutations, API interactions, computed values |
| **Frontend Components** | Key interactions | Vitest + Vue Test Utils | User events, conditional rendering, props |
| **E2E** | Critical user journeys | Playwright | Auth, timer lifecycle, settings persistence |

### 2.2 Testing Principles

- **Test behavior, not implementation**: Tests should assert outcomes and side effects, not internal method calls or private state.
- **Arrange-Act-Assert structure**: Every test follows the AAA pattern with clear separation between setup, execution, and verification.
- **One assertion concept per test**: A test should verify a single logical concept (though multiple `Assert` calls for the same concept are acceptable).
- **Deterministic tests**: No reliance on real time, network, or external services. Use `IDbConnection` mocks for Dapper, fake timers for frontend, and test containers for integration tests.
- **Tests must be fast**: Unit test suites must complete in under 30 seconds. Integration tests may use a separate, longer-running pipeline.

### 2.3 Test Naming Convention

```csharp
// C# — MethodName_Scenario_ExpectedBehavior
[Fact]
public async Task RegisterUserAsync_DuplicateUsername_ThrowsConflictException()

[Fact]
public async Task GetUserSessionsAsync_ValidUser_ReturnsOrderedSessions()
```

```typescript
// TypeScript — describe/it with natural language
describe('useTimerStore', () => {
  it('decrements remaining time each second when running', () => { ... })
  it('transitions to short break after completing a pomodoro', () => { ... })
})
```

### 2.4 What Must Be Tested

- **Every service method** must have at least one happy-path and one error-path test.
- **Every API endpoint** must have an integration test verifying status code, response shape, and auth guard.
- **Every Pinia store action** must have a unit test covering state transitions.
- **Validation logic** must be tested with boundary values (e.g., PIN with 5 digits, 6 digits, 7 digits; username with 2, 3, and 50 characters).

---

## 3. User Experience Consistency

### 3.1 Visual Design

- **Theme system**: All color values must be sourced from user settings (`themeFocus`, `themeShortBreak`, `themeLongBreak`). No hardcoded colors for mode-sensitive UI elements.
- **Component library**: Use Radix Vue components for interactive elements (buttons, inputs, cards). Custom elements must follow the same accessibility and styling patterns.
- **Responsive first**: Every view must be usable on viewports from 320px (mobile) to 1920px+ (desktop). Use Tailwind breakpoints (`sm`, `md`, `lg`, `xl`) consistently.
- **Consistent spacing**: Follow Tailwind's spacing scale. Use `gap-`, `p-`, and `m-` utilities. Avoid arbitrary pixel values.

### 3.2 Interaction Patterns

- **Immediate feedback**: Every user action (button click, form submit, setting change) must produce visible feedback within 100ms — either a state change, loading indicator, or optimistic update.
- **Loading states**: All API-dependent views must show a loading indicator while data is being fetched. Never show a blank or broken UI during loading.
- **Error states**: All API errors must be surfaced to the user with a clear, non-technical message. Include a retry mechanism where appropriate.
- **Auto-save settings**: Settings changes are persisted to localStorage immediately and synced to the API in the background for authenticated users. No explicit "Save" button required unless performing a bulk operation.

### 3.3 Guest vs. Authenticated Parity

- **Feature parity for core timer**: The timer, mode switching, and local settings must work identically for guest and authenticated users.
- **Graceful degradation**: Features requiring authentication (stats, rankings) must show a clear call-to-action to create an account, not an error.
- **No data loss**: Navigating between pages or refreshing must not lose timer state within the same session.

### 3.4 Accessibility

- **Keyboard navigable**: All interactive elements must be reachable and operable via keyboard (Tab, Enter, Space, Escape).
- **ARIA labels**: Provide `aria-label` or `aria-labelledby` for icon-only buttons and non-text controls.
- **Color contrast**: Text must meet WCAG 2.1 AA contrast ratio (4.5:1 for normal text, 3:1 for large text) against all theme backgrounds.
- **Screen reader support**: Timer state changes must be announced via `aria-live` regions.

### 3.5 Notification UX

- **Permission request**: Request browser notification permission only after the user explicitly enables notifications in settings, never on first load.
- **Sound preview**: Allow users to preview notification sounds before selecting them.
- **Fallback**: If browser notifications are denied or unavailable, use an in-app visual alert as fallback.

---

## 4. Performance Requirements

### 4.1 Response Time Targets

| Metric | Target | Measurement |
|--------|--------|-------------|
| **API response (p95)** | < 200ms | Server-side, excluding network latency |
| **API response (p99)** | < 500ms | Server-side, excluding network latency |
| **Frontend initial load (LCP)** | < 2.5s | Lighthouse on 4G simulation |
| **Frontend interaction (INP)** | < 200ms | Interaction to Next Paint |
| **Timer tick accuracy** | ±50ms | Measured against `Date.now()` over 25 minutes |
| **Settings save (perceived)** | < 100ms | Optimistic update to localStorage |

### 4.2 Database Performance

- **Required indexes**: Every foreign key column and every column used in `WHERE` or `ORDER BY` clauses must have an appropriate index.
- **No SELECT \***: Always specify explicit column lists in SQL queries for clarity and to prevent transferring unneeded data.
- **Pagination mandatory**: Any endpoint returning a list must support pagination (`limit` and `offset` or cursor-based). Default limit: 50, maximum: 200.
- **Connection pooling**: Use `IDbConnection` scoped per request via DI. Never hold connections open across requests.
- **Query monitoring**: Queries exceeding 100ms must be logged at `Warning` level for investigation.

### 4.3 Frontend Performance

- **Bundle budget**: Total JavaScript bundle must stay under 250KB gzipped. Monitor via Vite build output.
- **Lazy loading**: Route-level code splitting for all views except `HomeView`. Load non-critical components asynchronously.
- **Image optimization**: Use WebP format and appropriate sizing. Lazy-load below-fold images.
- **No memory leaks**: Clear all intervals, timeouts, and event listeners in `onUnmounted`. Verify with browser DevTools memory profiler on the timer page after 30+ minutes.
- **Reactive efficiency**: Avoid deep watchers (`{ deep: true }`) on large objects. Use `shallowRef` for data that does not need deep reactivity.

### 4.4 Scalability Guardrails

- **Stateless backend**: No server-side session state. All state lives in JWT claims or the database. Any instance can serve any request.
- **Horizontal scaling readiness**: No in-memory caches that require synchronization. If caching is added, use a shared store (e.g., Redis).
- **Rate limiting**: Apply rate limiting on authentication endpoints (`/api/auth/*`) — maximum 10 requests per minute per IP.
- **Load test baseline**: The API must sustain 100 concurrent users at 10 requests/second without degrading below p95 targets.

---

## 5. Governance

### 5.1 Principle Violations

- **Build-breaking changes**: Any change that violates these principles must be flagged during code review and resolved before merge.
- **Test failures block deployment**: No code may be deployed to production with failing tests.
- **Performance regressions**: If a change causes a measurable performance regression (>20% on any target metric), it must include a mitigation plan or be reverted.

### 5.2 Living Document

This constitution evolves with the project. Amendments require:
1. A clear rationale for the change
2. Agreement from the team
3. Update to this document before the new principle takes effect

---

*Last updated: March 3, 2026*
