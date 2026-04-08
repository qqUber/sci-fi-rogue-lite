# Asset Integration Guide — Sci-Fi Rogue Lite

Этот документ описывает, как наполнять проект контентом (ассетами), чтобы он стал полноценным и запускаемым приложением. Код проекта уже настроен и скомпилирован, теперь достаточно добавить визуальные и звуковые данные.

## 1. Структура папок

Для автоматической подхвата ассетов кодом и удобства работы используйте следующую структуру:

- **Assets/Art/** — Спрайты, текстуры, 3D модели.
- **Assets/Audio/** — Звуковые эффекты (SFX) и музыка.
- **Assets/Prefabs/** — Готовые игровые объекты (игроки, враги, пули).
- **Assets/Materials/** — Материалы для URP.
- **Assets/Animations/** — Контроллеры анимаций и клипы.
- **Assets/Scenes/** — Уровни игры.
- **Assets/Data/** — Конфигурации (ScriptableObjects).

## 2. Как добавить игрока (Player)

1. Создайте префаб в `Assets/Prefabs/Player.prefab`.
2. Добавьте на него компонент [PlayerController.cs](file:///c:/Users/AASS/IdeaProjects/sci-fi-rogue-lite/Assets/Scripts/Combat/PlayerController.cs).
3. Прикрепите спрайт или модель к дочернему объекту.
4. В поле `Weapons` добавьте префабы оружия.

## 3. Как добавить врага (Enemy)

1. Создайте префаб в `Assets/Prefabs/Enemies/`.
2. Добавьте компоненты [EnemyAI.cs](file:///c:/Users/AASS/IdeaProjects/sci-fi-rogue-lite/Assets/Scripts/Combat/EnemyManager.cs) и [HitDetection.cs](file:///c:/Users/AASS/IdeaProjects/sci-fi-rogue-lite/Assets/Scripts/Combat/HitDetection.cs).
3. Настройте `Archetype` (FastWeak, SlowStrong, Ranged).
4. Зарегистрируйте префаб в [EnemySpawner.cs](file:///c:/Users/AASS/IdeaProjects/sci-fi-rogue-lite/Assets/Scripts/Combat/EnemySpawner.cs) (поле `Enemy Prefabs`).

## 4. Настройка биомов (Biomes)

Для каждого биома нужно создать файл данных:
1. `Right Click -> Create -> SciFiRogueLite -> Biome Data`.
2. Положите файл в `Assets/Data/Biomes/`.
3. Настройте цвета тумана, музыку и типы врагов, которые там спавнятся.

## 5. Визуальные эффекты (VFX)

Система пуллинга в [VFXPool.cs](file:///c:/Users/AASS/IdeaProjects/sci-fi-rogue-lite/Assets/Scripts/VFX/VFXPool.cs) ожидает префабы для:
- `HitEffect` (вспышка при попадании).
- `Explosion` (взрыв).
- `Status` (эффекты состояний).

Создайте их и перетащите в объект `VFXPool` на сцене.

## 6. Запуск первой сцены

Для полноценного запуска создайте сцену `Main` в `Assets/Scenes/` и добавьте на нее:
1. **GlobalManagers** (GameObject):
   - [UIManager.cs](file:///c:/Users/AASS/IdeaProjects/sci-fi-rogue-lite/Assets/Scripts/UI/UIManager.cs)
   - [WaveManager.cs](file:///c:/Users/AASS/IdeaProjects/sci-fi-rogue-lite/Assets/Scripts/Waves/WaveManager.cs)
   - [DifficultyManager.cs](file:///c:/Users/AASS/IdeaProjects/sci-fi-rogue-lite/Assets/Scripts/Campaign/DifficultyManager.cs)
   - [VFXPool.cs](file:///c:/Users/AASS/IdeaProjects/sci-fi-rogue-lite/Assets/Scripts/VFX/VFXPool.cs)
2. **Player** (ваш префаб с тегом "Player").
3. **EnemySpawner** — объект со скриптом спавнера.

## 7. Автогенерация минимально рабочего контента

В проект добавлен автоматический builder, который создает структуру контента из этого гайда:

- Меню Unity: `Tools -> SciFi Rogue Lite -> Build Content From ASSETS_GUIDE`
- Что создается автоматически:
  - `Assets/Scenes/Main.unity` + запись в Build Settings
  - `Assets/Prefabs/Player.prefab`
  - `Assets/Prefabs/Enemies/*`
  - `Assets/Prefabs/Weapons/BasicBlaster.prefab`
  - `Assets/Data/Biomes/*`
  - `Assets/Data/Waves/DefaultWaveConfig.asset`
  - Плейсхолдер-спрайты и материалы

BatchMode запуск:

```bash
Unity.exe -batchmode -quit -projectPath "<projectPath>" -executeMethod SciFiRogueLite.EditorTools.AssetGuideContentBuilder.BuildFromGuideBatchMode
```

## Технические требования

- **Sprites:** Рекомендуемый формат — `.png`, тип `Sprite (2D and UI)`.
- **Audio:** Музыка — `.ogg` или `.mp3`, SFX — `.wav`.
- **Target Resolution:** 1280x800 (Steam Deck). Проверяйте читаемость текста в `Game View`.

---
*Документ подготовлен для обеспечения быстрого старта разработки контента.*
