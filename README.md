# signals-core

Библиотека предметной логики `SignalProcessing.Core` и проект модульных тестов `SignalProcessing.Core.Tests` для обработки одномерных дискретных сигналов.

## Требования

- .NET Framework 4.8
- Visual Studio 2022 (или совместимая версия)

## Состав решения

- `SignalProcessing.Core.sln` — решение библиотеки и модульных тестов.
- `SignalProcessing.Core` — библиотека классов предметной логики (собирается независимо от графического приложения).
- `SignalProcessing.Core.Tests` — проект модульных тестов на xUnit 2.x.

## Связанные репозитории

Библиотека используется в WPF-приложении из репозитория:
https://github.com/ghukjmbnv/signals-generator-app

Оба репозитория клонируются в один родительский каталог рядом друг с другом под своими именами:

```text
<рабочий каталог>\
├── signals-core\
└── signals-generator-app\
```

Решение `SignalGenerator.sln` ссылается на проект библиотеки по относительному пути `..\signals-core\SignalProcessing.Core\SignalProcessing.Core.csproj`, поэтому имена каталогов и их расположение изменять нельзя.

## Состав библиотеки

| Класс | Назначение | Исключения и условия |
| --- | --- | --- |
| `SingleChannelSignal` | Хранит массив отсчётов (`Data`) и частоту квантования (`Frequency`, Гц) | `ArgumentNullException` при `data == null`; `ArgumentOutOfRangeException` при `frequency <= 0` |
| `SingleChannelSignalWriter` | Записывает частоту и отсчёты сигнала в текстовый файл | `ArgumentNullException` при `signal == null`; `ArgumentException` при пустом пути |
| `SingleChannelSignalReader` | Читает сигнал из текстового файла | `ArgumentException` при пустом пути; `InvalidDataException` при пустом файле, нечисловой строке или неположительной частоте |
| `OfflineFilter` | Офлайн-фильтрация скользящим средним с симметричным окном | `ArgumentNullException` при `data == null`; `ArgumentOutOfRangeException` при неположительном или чётном `windowSize` |
| `OnlineFilter` | Потоковая фильтрация скользящим средним на основе `CircularBuffer<float>` и скользящей суммы `double` | `ArgumentOutOfRangeException` при `windowSize <= 0`; `ArgumentNullException` при `data == null` |
| `SignalOperations` | Поэлементное суммирование (`Sum`) и последовательная склейка (`Concat`) сигналов | `ArgumentNullException` при `signals == null` или `null`-элементе; `ArgumentException` при пустом списке или расхождении частот более 1e-5 Гц |
| `CircularBuffer<T>` | Циклический буфер фиксированной ёмкости на массиве с добавлением и индексированием за O(1) | `ArgumentOutOfRangeException` при `capacity <= 0` или выходе индекса за `[0, Count - 1]` |
| `Resampler` | Пересчёт сигнала на новую частоту квантования линейной интерполяцией | `ArgumentNullException` при `signal == null`; `ArgumentOutOfRangeException` при `newFrequency <= 0` |
| `OfflineMedianFilter` | Офлайн медианный фильтр с симметричным нечётным окном | `ArgumentNullException` при `data == null`; `ArgumentOutOfRangeException` при неположительном или чётном `windowSize` |
| `OnlineMedianFilter` | Потоковый медианный фильтр на основе `CircularBuffer<float>` | `ArgumentOutOfRangeException` при неположительном или чётном `windowSize`; `ArgumentNullException` при `data == null` |
| `SingleChannelRangeAnalyzer` | Поиск участков выхода сигнала за заданный диапазон `[min, max]` | `ArgumentOutOfRangeException` при `min > max` или `minLength <= 0`; `ArgumentNullException` при `data == null` |
| `OutOfRangeEventArgs` | Границы участка выхода сигнала за диапазон | `ArgumentOutOfRangeException` при отрицательном `start` или `end < start` |
| `ThresholdCutter` | Пороговое ограничение значений сигнала сверху и снизу | `ArgumentNullException` при `signal == null`; `InvalidOperationException` при вызове без сигнала |
| `MarkupWriter` / `MarkupLoader` | Сохранение и загрузка разметки интервалов зашкалов | `ArgumentNullException`, `ArgumentException`, `InvalidDataException` |

## Запуск тестов

Для запуска модульных тестов используются NuGet-пакеты:
- `xunit` (ветка 2.x, версия `2.9.3`)
- `xunit.runner.visualstudio` (`2.8.2`)
- `Microsoft.NET.Test.Sdk` (`17.11.1`)

Порядок запуска в Visual Studio:
1. Открыть решение `SignalProcessing.Core.sln`.
2. Выполнить восстановление NuGet-пакетов (происходит автоматически при сборке) и собрать решение (`Build → Build Solution`).
3. Открыть окно `Test → Test Explorer` и нажать `Run All Tests`.

## Генераторы сигналов (Strategy и Simple Factory)

- `SamplingParameters` — неизменяемые общие параметры дискретизации (`SamplingRate`, `Duration`, `SampleCount`, `TimeAt`).
- `ISignalGenerator` — общий интерфейс генерации сигнала.
- `GeneratorParameters` и наследники: `SineParameters`, `LineParameters`, `NoiseParameters`, `SquareParameters`, `SawtoothParameters`, `TriangleParameters`.
- Реализации генераторов: `SineGenerator`, `LineGenerator`, `NoiseGenerator`, `SquareGenerator` (меандр), `SawtoothGenerator` (пилообразный), `TriangleGenerator` (треугольный).
- `SignalGeneratorFactory.Create(GeneratorParameters)` — простая фабрика, создающая нужный генератор по типу параметров.

## Анализ пересечений порога (Observer)

- `CrossingDirection` — направление пересечения порога (`Up`, `Down`).
- `SignalMarker` — неизменяемая модель маркера пересечения (индекс отсчёта и направление).
- `SignalAnalysisResult` — неизменяемый результат анализа со ссылкой на сигнал и коллекцией маркеров `AsReadOnly()`.
- `MarkerDetectedEventArgs` — данные события обнаружения маркера (вычисленные `Time` в секундах и `Value`).
- `ThresholdAnalyzer` — источник события `MarkerDetected`; проверяет `signal`, `threshold` и отсутствие `NaN`/бесконечности до генерации событий.
- `CrossingCounter` — подписчик, подсчитывающий число пересечений вверх (`UpCount`) и вниз (`DownCount`).
- `PeriodEstimator` — подписчик, оценивающий средний период сигнала по последовательным пересечениям порога вверх (`EstimatedPeriod`).
