# Domain Pitfalls: v3.0 Early Access

**Domain:** 2.5D Roguelite (Unity URP)
**Researched:** 2026-04-06

---

## Critical Pitfalls

Mistakes that cause rewrites, negative reviews, or EA failure.

### Pitfall 1: Polish Before Content Stability

**What goes wrong:** Hours on screen shake, but weapon system changes and polish breaks.

**Prevention:**
1. **Content lock before polish phase**
2. Document all game feel requirements per system
3. Polish iteratively as content stabilizes

**Detection:** "Polishing" while "adding features" = warning.

---

### Pitfall 2: Fake AI at Launch

**What goes wrong:** "AI NPCs" promised but mock `AdaptiveNNComponent` produces no visible behavior difference.

**Prevention:**
1. **Either implement functional behavior OR remove AI claims**
2. Define "visible AI behavior" metrics before implementation
3. Playtest with external users who don't know it's mock

**Detection:** Internal testers saying "I don't notice the AI" = needs work.

---

### Pitfall 3: Steam Deck "Good Enough"

**What goes wrong:** Works on emulator, runs at 15fps in biome 3 on real Deck.

**Prevention:**
1. **Weekly hardware testing on real Deck (not emulator)**
2. Test at worst-case (max enemies, complex biome)
3. Set explicit frame rate floors, not averages

**Detection:** Any frame drop below 30fps in testing = not ready.

---

### Pitfall 4: Scope Creep in Content Phase

**What goes wrong:** "One more enemy type" = 15 unpolished instead of 8 polished.

**Prevention:**
1. **Fixed content count per phase, no additions**
2. Quality over quantity (8 polished > 15 basic)
3. "Polish existing" always available, never "add more"

---

## Moderate Pitfalls

### Pitfall 5: Generic Sound Design
**What:** Weapon sounds don't match weapon feel.
**Prevention:** Prioritize weapon impacts, test in context.

### Pitfall 6: Missing Build Synergy
**What:** Combining weapons feels no different than using one.
**Prevention:** Design 3-5 explicit synergy patterns, track build variety.

### Pitfall 7: Tutorial Overload
**What:** Walls of text at game start.
**Prevention:** Teach by doing, contextual tooltips.

---

## Minor Pitfalls

| Pitfall | Prevention |
|---------|------------|
| Achievement spam | 15-25 meaningful achievements |
| Save abuse | Limit quick save or disable |
| Meta without core | Core loop compelling before progression |
| Uniform hit stop | Variable duration by damage |
| Particle spam | Pool with budget, prioritize impacts |
| Sound clipping | Audio ducking, priority system |

---

## Phase-Specific Warnings

| Phase | Likely Pitfall | Mitigation |
|-------|---------------|------------|
| Content | Scope creep | Fixed counts, no additions |
| Polish | Polish changing systems | Content lock first |
| Steam Deck | Emulator-only testing | Weekly hardware testing |
| Marketing | Generic trailer | Gameplay-first, 30s hook |
| Launch | No playtesting | External beta before EA |

---

## Game Feel Anti-Patterns

### Too Much Screen Shake
**What:** Every hit shakes screen.
**Instead:** Shaking reserved for heavy hits, intensity scaling.

### Uniform Hit Stop
**What:** Same freeze for all impacts.
**Instead:** Variable by damage dealt, enemy type.

### Particle Spam
**What:** Hundreds on every death.
**Instead:** Pool with budget, prioritize impact particles.

---

## Performance Pitfalls (Steam Deck)

| Pitfall | Prevention |
|---------|------------|
| Particles + complex biome = 10fps | Biome-specific budgets, complexity scaling |
| Wave spawn frame spike | Object pooling mandatory, pre-warm pools |
| Shader compilation stutter | Pre-warm shaders, loading screen |
| Memory pressure late-game | Aggressive pooling, memory monitoring |

---

## Sources

- GDC postmortems (Hades, Dead Cells) (HIGH)
- Steam roguelite negative review analysis (MEDIUM)
- Unity performance guides (HIGH)
- Game feel articles and talks (HIGH)
- Existing codebase review (HIGH)
