<p align="center"><img src="docs/cover-ru.webp" width="260" alt="Обложка: дверь с буквой Ё" /></p>
<h1 align="center">UKR and RU by Siafu</h1>
<p align="center">Русский и украинский языки для игры <a href="https://store.steampowered.com/app/2524930/">We Escaped a Twisted Game</a>.<br />Меню, записки, надписи на стенах, загадки и финалы.</p>
<p align="center"><a href="https://github.com/Siafu8/twisted-game-ukr-ru/releases/download/v1.0.0/UKR_RU_by_Siafu_1.0.0.zip"><b>Скачать 1.0.0</b></a><br />ZIP на 47 МБ для Windows. Оба языка в одном архиве.</p>
<p align="center"><a href="README.md">Українська</a> · <b>Русский</b> · <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3862433480">Руководство в Steam</a></p>

![Экран загрузки: дом, из которого надо сбежать](docs/ru/load.webp)

Это квест на двоих, где загадки держатся на словах и буквах. Каждую из них можно решить на русском, английский не нужен.

## Что переведено

- Меню, настройки, подсказки, реплики и сообщения об ошибках.
- Записки, свитки, телевизор и надписи на стенах. Всего около 400 строк на каждом языке.
- Картинки: граффити, чертёж и экраны финалов.
- Загадки. Стих-шифр написан отдельно для каждого языка, и ответ складывается из русских букв.
- Буквы. В игре кириллицы не было, поэтому она нарисована заново: кровавая, нацарапанная и торжественная.

Напарнику мод не обязателен: он меняет только то, что видишь ты. Игра по-прежнему получает английские ответы.

## Снимки

<table>
<tr>
<td width="33%"><img src="docs/ru/menu.webp" alt="Главное меню" /><br />Главное меню</td>
<td width="33%"><img src="docs/ru/set.webp" alt="Настройки, язык выбирается здесь" /><br />Настройки, язык выбирается здесь</td>
<td width="33%"><img src="docs/ru/evil.webp" alt="Граффити нарисовано заново" /><br />Граффити нарисовано заново</td>
</tr>
</table>

<details>
<summary><b>Ещё шесть, со спойлерами</b></summary>

<table>
<tr>
<td width="50%"><img src="docs/ru/poem.webp" alt="Стих на стене, в нём спрятана загадка" /><br />Стих на стене, в нём спрятана загадка</td>
<td width="50%"><img src="docs/ru/tiles.webp" alt="Подсказка на кафеле" /><br />Подсказка на кафеле</td>
</tr>
<tr>
<td width="50%"><img src="docs/ru/trust.webp" alt="Дом спрашивает, доверяете ли вы друг другу" /><br />Дом спрашивает, доверяете ли вы друг другу</td>
<td width="50%"><img src="docs/ru/tv.webp" alt="Телевизор предлагает поиграть" /><br />Телевизор предлагает поиграть</td>
</tr>
<tr>
<td width="50%"><img src="docs/ru/scroll.webp" alt="Свитки с историей Беатрис" /><br />Свитки с историей Беатрис</td>
<td width="50%"><img src="docs/ru/theatre.webp" alt="Кукольный театр" /><br />Кукольный театр</td>
</tr>
</table>

</details>

## Установка

1. Закрой игру.
2. В библиотеке Steam: правая кнопка на игре, **Управление**, **Просмотреть локальные файлы**.
3. Распакуй всё содержимое архива в ту папку, где лежит `We Escaped a Twisted Game.exe`.
4. Запусти игру через Steam. Первый запуск долгий, до нескольких минут: игра готовит файлы для мода. Не закрывай её.

Должно получиться так:

```
We Escaped a Twisted Game
├─ We Escaped a Twisted Game.exe
├─ BepInEx                 загрузчик, в нём и мод
├─ dotnet
├─ winhttp.dll
├─ doorstop_config.ini
└─ .doorstop_version
```

**Язык** берётся из твоей системы. Поменять можно в игре: **Настройки**, **Графика**, **Язык / Language**.

**Как убрать.** Удали из папки игры `BepInEx`, `dotnet`, `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version` и `UKR_RU_by_Siafu.txt`. Файлы самой игры мод не меняет.

## Если что-то не так

| Что случилось | Что сделать |
|---|---|
| Игра осталась на английском | Проверь, что `winhttp.dll` и папка `BepInEx` лежат рядом с `We Escaped a Twisted Game.exe`, а не в отдельной папке. Потом посмотри язык в настройках игры |
| Первый запуск идёт очень долго | Так и должно быть, дальше игра стартует как обычно |
| После обновления игры мод не работает | Напиши, посмотрю |
| Нашлась ошибка в переводе | Напиши, в какой комнате, и приложи снимок экрана. Решения загадок прячь под спойлер |

Писать можно в [Issues](https://github.com/Siafu8/twisted-game-ukr-ru/issues) или в комментариях к [руководству](https://steamcommunity.com/sharedfiles/filedetails/?id=3862433480).

**Ещё не проверено:** полное прохождение вдвоём, Linux и Steam Deck.

## Как это работает

Мод подменяет текст только в тот момент, когда игра его рисует. Внутри она по-прежнему видит английские строки, поэтому коды, загадки и сеть не меняются.

| Папка | Что внутри |
|---|---|
| [`translation/texts.txt`](translation/texts.txt) | Все тексты: английский, русский, украинский. Там есть и ответы |
| [`translation/letters.txt`](translation/letters.txt) | Буквы для загадки со стихом |
| [`fonts/`](fonts) | Шрифты мода |
| [`pictures/`](pictures) | Перерисованные картинки |
| [`src/`](src) | Код мода на C# |
| [`tools/build.sh`](tools/build.sh) | Собирает папку мода |

Чтобы собрать мод самому, нужны Git Bash, [.NET SDK](https://dotnet.microsoft.com/download) и игра, которую уже запускали с модом:

```bash
bash tools/build.sh "D:/Steam/steamapps/common/We Escaped a Twisted Game/We Escaped a Twisted Game"
```

Папку `build/UKR_RU_by_Siafu` скопируй поверх `BepInEx/plugins/UKR_RU_by_Siafu`.

## Лицензии

- Загрузчик: [BepInEx](https://github.com/BepInEx/BepInEx) 6, LGPL-2.1.
- Заглавные буквы SiafuCapitals собраны из частей шрифта Cinzel, SIL OFL 1.1, текст в [`fonts/OFL.txt`](fonts/OFL.txt).
- SiafuBlood и SiafuScratch нарисованы для этого мода.

Мод неофициальный и не связан с Deluded Games. Сама игра и её изображения принадлежат авторам.

Сделано [Siafu](https://github.com/Siafu8).
