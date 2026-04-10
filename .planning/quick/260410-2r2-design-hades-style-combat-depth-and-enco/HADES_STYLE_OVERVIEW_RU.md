# 🎮 Как сделать Hades-Style Combat: Краткий Гид

## 📋 Что нужно сделать (пошагово)

### Фаза 1: Фундамент (Недели 1-2)
**Приоритет: ВЫСОКИЙ**

1. **Система комнатных энкаунтеров**
   - Превратить WaveManager в EncounterManager
   - Добавить типы комнат: Combat, Elite, Boss, Reward, Shop
   - Сделать двери запирающимися во время боя

2. **Система вознаграждений**
   - Выбор из 3 наград после каждой комнаты
   - Тiers: Common → Rare → Epic → Legendary
   - Nanite Enhancements (аналог Boons из Hades)

### Фаза 2: Разнообразие (Недели 3-4)
**Приоритет: ВЫСОКИЙ**

1. **Элементальные модификаторы врагов**
   - Fire (DoT урон)
   - Ice (замедление)
   - Electric (chain damage)
   - Void (shield bypass)

2. **Синергии врагов**
   - Tank + DPS (один танкует, другой бьёт)
   - Swarm + Support (маленькие + лечение)
   - Elite Leader (баффает группу)

### Фаза 3: Глубина (Недели 5-6)
**Приоритет: СРЕДНИЙ**

1. **Система апгрейдов**
   - 5 архетипов: Fire, Ice, Electric, Void, Kinetic
   - Пассивные апгрейды (статы)
   - Активные способности (кулдауны)

2. **Боссовые энкаунтеры**
   - Multi-phase fights (3 фазы)
   - Telegraphed attacks (предупреждения)
   - Attack pattern library

### Фаза 4: Мета-прогрессия (Недели 7-8)
**Приоритет: СРЕДНИЙ**

1. **Persistent unlocks**
   - Quantum Residue (валюта между забегами)
   - Новое оружие, скины, способности

2. **Run statistics**
   - Total runs, wins, deaths
   - Favorite weapon, archetypes played

### Фаза 5: Полировка (Недели 9-10)
**Приоритет: НИЗКИЙ**

1. **Steam Deck оптимизация**
   - 60 FPS standard
   - Object pooling для всех сущностей

2. **Баланс и тюнинг**
   - 50+ playtest runs
   - Tune difficulty, rewards, pacing

---

## 🎯 Ключевые принципы (из Hades)

### 1. **Темп боя**
```
Короткие комнаты (30-90 сек) → Выбор награды → Следующая комната
```
- Никогда не затягивается
- Всегда есть чувство прогресса
- Чередование: intense combat → breather → reward

### 2. **Enemy Variety**
```csharp
// Пример: EnemyData уже поддерживает variants!
public class EnemyData {
    public EnemyArchetype archetype; // FastWeak, SlowStrong, Ranged
    public ElementalOverlay elemental; // NEW: Fire, Ice, Electric, Void
    public string[] synergyTags; // NEW: "tank", "support", "swarm"
}
```

### 3. **Reward Pacing**
```
После каждой combat комнаты:
- Выбор из 3 наград
- Can skip to preserve HP
- Synergies with existing build
```

### 4. **Build Variety**
```
5 архетипов = 5 разных стилей игры:
- Fire: Aggressive, DoT-focused
- Ice: Defensive, control
- Electric: Chain damage, AoE
- Void: Shield bypass, execute
- Kinetic: Pure damage, burst
```

---

## 💡 Что уже есть в вашем проекте

### ✅ Сильные стороны (можно использовать):
- **EnemyData variant system** - готово! Уже поддерживает архетипы
- **BossData phase/pattern system** - готово! Мультифазные боссы
- **WeaponData synergy system** - готово! SynergyPartner + ModSlots
- **WaveManager state machine** - отлично для room lifecycle
- **SkillTreeData** - можно адаптировать для meta-progression

### ⚠️ Что нужно добавить:
- EncounterManager (комнаты вместо волн)
- RewardSystem (выбор наград)
- UpgradeSystem (пассивные/активные способности)
- MetaProgressionSystem (persistent unlocks)
- EnemySynergyAI (координация групп)

---

## 🚀 С чего начать прямо сейчас

### Шаг 1: Создать EncounterManager
```csharp
// Assets/Scripts/Encounter/EncounterManager.cs
public class EncounterManager : MonoBehaviour
{
    public enum RoomType {
        SecuritySector,    // Combat
        OfficerQuarters,   // Elite
        CommandCenter,     // Boss
        SupplyDepot,       // Reward
        TradingPost,       // Shop
        HazardZone,        // Challenge
        DataTerminal,      // Story
        MedicalBay         // Healing
    }

    public void StartEncounter(RoomEncounterData encounter)
    {
        // Lock doors
        // Spawn enemies
        // Track completion
        // Trigger reward phase
    }
}
```

### Шаг 2: Создать RoomEncounterData
```csharp
// Assets/Scripts/Data/RoomEncounterData.cs
[CreateAssetMenu(fileName = "RoomEncounter", menuName = "Roguelite/Room Encounter")]
public class RoomEncounterData : ScriptableObject
{
    public RoomType roomType;
    public EnemySpawnData[] enemySpawns;
    public RewardPoolData rewardPool;
    public int scrapRewardMin;
    public int scrapRewardMax;
}
```

### Шаг 3: Добавить reward choice UI
```
После завершения комнаты:
- Показать 3 карточки с наградами
- Игрок выбирает одну
- Применить эффект
- Продолжить к следующей комнате
```

---

## 📊 Complexity Assessment

| Область | Сложность | Время | Риск |
|---------|-----------|-------|------|
| Encounter Manager | Medium | 2-3 нед | Medium |
| Enemy Synergy | Medium | 1-2 нед | Low |
| Reward System | High | 3-4 нед | High |
| Upgrade System | Medium | 2-3 нед | Medium |
| Boss Patterns | Medium | 2-3 нед | Low |
| Meta-Progression | Low | 1-2 нед | Low |

**Total:** 11-17 недель (solo, part-time)

---

## 🎮 Hades → Sci-Fi Translation

| Hades Element | Sci-Fi Equivalent |
|---------------|-------------------|
| Olympian Boons | Nanite Enhancements |
| Olympian Gods | Core Types (Fire/Ice/Electric/Void) |
| Darkness/Keys | Quantum Residue |
| Mirror of Night | Cybernetic Implants |
| Weapon Aspects | Weapon Variants |
| Keepsakes | Combat Programs |
| Thanatos Fights | Hazard Zones (timed) |

---

## 📝 Следующие шаги

1. **Прочитать полный DESIGN.md** (60 KB, очень детально)
2. **Определить приоритеты** исходя из вашего timeline
3. **Начать с Phase 1** (Foundation) - это критичный путь
4. **Создать test encounter** для ранней валидации
5. **Профилировать на Steam Deck** как можно раньше

---

**Хотите начать реализацию?** Могу создать конкретные таски для Phase 1 (Foundation) через `/gsd-plan-phase`.
