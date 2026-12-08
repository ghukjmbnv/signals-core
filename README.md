# signals-core

Библиотека предметной логики `SignalProcessing.Core` для обработки одномерных дискретных сигналов.

## Требования

- .NET Framework 4.8
- Visual Studio 2022 (или совместимая версия)

## Состав решения

- `SignalProcessing.Core.sln` — решение библиотеки.
- `SignalProcessing.Core` — библиотека классов предметной логики (собирается самостоятельно, без графического приложения).

## Связанные репозитории

Библиотека используется в WPF-приложении из репозитория:
https://github.com/ghukjmbnv/signals-generator-app

Для совместной работы с приложением оба репозитория клонируются в один родительский каталог рядом друг с другом под своими именами:

```text
<рабочий каталог>\
├── signals-core\
└── signals-generator-app\
```

Решение `SignalGenerator.sln` в парном репозитории ссылается на проект библиотеки по относительному пути `..\signals-core\SignalProcessing.Core\SignalProcessing.Core.csproj`, поэтому имена каталогов и их взаимное расположение изменять нельзя. При этом библиотека `SignalProcessing.Core.sln` собирается полностью независимо.

## Состав библиотеки

| Класс | Назначение | Исключения и условия |
| --- | --- | --- |
| `SingleChannelSignal` | Хранит массив отсчётов одномерного сигнала и частоту квантования (Гц), позволяет получить ось времени | `ArgumentNullException`, если массив отсчётов равен `null`; `ArgumentOutOfRangeException`, если частота не положительна |
| `SingleChannelSignalWriter` | Записывает сигнал в текстовый файл (частота в первой строке, далее значения отсчётов) | `ArgumentNullException`, если сигнал или путь равен `null`; `ArgumentException`, если путь пустой |
| `SingleChannelSignalReader` | Читает сигнал из текстового файла формата `SingleChannelSignalWriter` | `ArgumentException`, если путь пустой; `InvalidDataException`, если файл пуст, строка не является числом или частота не положительна |
| `OfflineFilter` | Выполняет офлайн-фильтрацию сигнала скользящим средним с симметричным окном | `ArgumentNullException`, если массив данных равен `null`; `ArgumentOutOfRangeException`, если размер окна не положителен или чётен |
| `OnlineFilter` | Выполняет потоковую (онлайн) фильтрацию скользящим средним с сохранением состояния между вызовами | `ArgumentOutOfRangeException`, если размер окна не положителен; `ArgumentNullException`, если массив данных равен `null` |
| `SingleChannelRangeAnalyzer` | Ищет непрерывные участки выхода сигнала за заданный диапазон `[min, max]` с минимальной длительностью | `ArgumentOutOfRangeException`, если `min > max` или `minLength <= 0`; `ArgumentNullException`, если массив данных равен `null` |
| `OutOfRangeEventArgs` | Хранит индексы начала и конца участка выхода сигнала за диапазон | `ArgumentOutOfRangeException`, если индексы отрицательны или `end < start` |
| `ThresholdCutter` | Ограничивает значения сигнала сверху и/или снизу заданными порогами | `ArgumentNullException`, если сигнал равен `null`; `InvalidOperationException`, если сигнал не установлен перед обрезкой |
| `MarkupWriter` | Сохраняет список интервалов разметки зашкалов в текстовый файл | `ArgumentNullException`, если список разметки равен `null`; `ArgumentException`, если путь пустой |
| `MarkupLoader` | Загружает частоту и список интервалов разметки зашкалов из текстового файла | `ArgumentException`, если путь пустой; `InvalidDataException`, если файл повреждён |
