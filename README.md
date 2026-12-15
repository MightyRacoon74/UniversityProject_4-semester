# Coin Runner — Unity-проект по кейс-задаче № 5

Учебный проект по производственной практике (09.03.03 «Прикладная информатика», профиль «Геймдизайн и разработка игр»).

Проект выполнен в Unity **6000.6.8f1** с пакетами URP, Input System и **Cinemachine 6.6.0**. Основная сцена — `Assets/Scenes/SampleScene.unity`.

## Готовые сборки

Готовая Windows x64-сборка доступна в разделе
[Releases](https://github.com/MightyRacoon74/UniversityProject_4-semester/releases/tag/v1.0):
скачайте ZIP, распакуйте и запустите `CoinRunner.exe`.
Папку `CoinRunner_Data` нельзя удалять или отделять от exe.

## Что реализовано

- **Cinemachine:** главная камера с `CinemachineBrain`, объект `VirtualCamera` с `CinemachineCamera`, `CinemachineFollow` и `CinemachineRotationComposer`; камера следит за игроком.
- **Бонус:** объект `Bonus` с дочерним `BonusVisual` (Animator) и триггерной зоной. Animator-контроллер `Bonus.controller` содержит состояния `Idle` и `Active`, переходы по булеву параметру `PlayerInside`. Скрипт `BonusTrigger.cs` включает и выключает анимацию при входе и выходе игрока из зоны, один раз начисляет бонусные монеты.
- **Монеты и кошелёк:** 10 монет с триггерными коллайдерами, вращением и покачиванием; `Coin.cs` добавляет монеты в `Wallet.cs`; `HudController.cs` отображает количество монет.
- **Взрывные бочки:** `ExplosiveBarrel.cs`; срабатывание при столкновении игрока на скорости выше `minImpactSpeed` (бег — 7 м/с, ходьба — 4 м/с, порог — 5 м/с); запуск частиц взрыва, уничтожение игрока и бочки.
- **Подвижные препятствия:** `Hazard.cs`; два препятствия движутся по осям X и Z, наносят 25 урона с интервалом 0,6 с. При нуле HP объект игрока уничтожается, `GameManager.cs` показывает панель поражения и перезапускает сцену по `R`.
- **Системы частиц:** `MovementParticles` у игрока (включаются при движении) и `Explosion` у бочек.
- **HUD:** Canvas с заголовком, количеством монет и здоровьем; панель поражения.

## Управление

| Клавиша | Действие |
|---|---|
| `W`, `A`, `S`, `D` или стрелки | движение |
| `Shift` | бег |
| `R` | начать заново после поражения |

## Запуск

1. Откройте проект в Unity 6000.6.8f1.
2. Откройте сцену `Assets/Scenes/SampleScene.unity`.
3. Нажмите Play.

Сцену, материалы и анимации можно пересобрать скриптом `Assets/Editor/Case5Builder.cs` в открытой сцене `SampleScene` (методы `BuildScene` и `BuildWindowsPlayer`) через редактор или MCP. Метод `BuildWindowsPlayer` дополнительно собирает Windows-версию.

## Скриншоты

![Старт игры](Screenshots/unity_start.png)

![Движение и частицы](Screenshots/unity_moving.png)

![Активная анимация бонуса и кошелёк](Screenshots/unity_bonus.png)

![Рывок к взрывной бочке](Screenshots/unity_barrel_approach.png)

![Урон от подвижного препятствия](Screenshots/unity_hazard.png)

![Поражение после взрыва](Screenshots/unity_gameover.png)

![Перезапуск игры](Screenshots/unity_restart.png)

## Структура

| Путь | Назначение |
|---|---|
| `Assets/Scenes/SampleScene.unity` | основная сцена |
| `Assets/Scripts/CoinRunner/PlayerController.cs` | движение игрока, бег, частицы движения, удар о бочку |
| `Assets/Scripts/CoinRunner/PlayerHealth.cs` | здоровье и уничтожение игрока |
| `Assets/Scripts/CoinRunner/Wallet.cs` | кошелёк |
| `Assets/Scripts/CoinRunner/Coin.cs` | сбор монет |
| `Assets/Scripts/CoinRunner/BonusTrigger.cs` | вход/выход из зоны бонуса, Animator |
| `Assets/Scripts/CoinRunner/ExplosiveBarrel.cs` | взрыв бочки |
| `Assets/Scripts/CoinRunner/Hazard.cs` | подвижные препятствия и урон |
| `Assets/Scripts/CoinRunner/HudController.cs` | HUD |
| `Assets/Scripts/CoinRunner/GameManager.cs` | поражение и перезапуск |
| `Assets/Editor/Case5Builder.cs` | автоматическая сборка сцены и Windows-сборки |
| `Assets/Animations/Bonus.controller` | Animator-контроллер бонуса |
| `Assets/Animations/BonusIdle.anim`, `BonusActive.anim` | анимационные клипы бонуса |
