# RPG Game and Business Logic Engine (Practical Work 14)

Навчальний об'єктно-орієнтований проєкт на C# (.NET 8).

## Архітектурний шар Business Logic (Core.Game.Combat)
- `CombatCalculator`: реалізація фізичної та повної магічної формули шкоди з резистами, обходом супротиву (res penetration), бафами та дебафами.
- `TurnHistoryManager`: інкапсуляція історії кроків та покрокових журналів.
- `TurnQueue`: розрахунок ініціативи та черги дій на основі характеристики `Speed`.

## Збирання та запуск
```bash
dotnet build
dotnet test
cd src/CLI
dotnet run
```