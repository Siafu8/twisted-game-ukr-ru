<p align="center"><img src="docs/cover-uk.webp" width="260" alt="Обкладинка: двері з літерою Ї" /></p>
<h1 align="center">UKR and RU by Siafu</h1>
<p align="center">Українська та російська мови для гри <a href="https://store.steampowered.com/app/2524930/">We Escaped a Twisted Game</a>.<br />Меню, записки, написи на стінах, загадки й фінали.</p>
<p align="center"><a href="https://github.com/Siafu8/twisted-game-ukr-ru/releases/download/v1.0.0/UKR_RU_by_Siafu_1.0.0.zip"><b>Завантажити 1.0.0</b></a><br />ZIP на 47 МБ для Windows. Обидві мови в одному архіві.</p>
<p align="center"><b>Українська</b> · <a href="README.ru.md">Русский</a> · <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3862423871">Посібник у Steam</a></p>

![Екран завантаження: будинок, з якого треба втекти](docs/uk/load.webp)

Це квест на двох, де загадки тримаються на словах і літерах. Кожну з них можна розв'язати українською, англійська не потрібна.

## Що перекладено

- Меню, налаштування, підказки, репліки та повідомлення про помилки.
- Записки, сувої, телевізор і написи на стінах. Разом близько 400 рядків кожною мовою.
- Картинки: графіті, креслення й екрани фіналів.
- Загадки. Вірш-шифр написано окремо для кожної мови, і відповідь складається з українських літер.
- Літери. У грі кирилиці не було, тому її намальовано заново: криваву, подряпану й урочисту.

Напарнику мод не обов'язковий: він змінює лише те, що бачиш ти. Гра, як і раніше, отримує англійські відповіді.

## Знімки

<table>
<tr>
<td width="33%"><img src="docs/uk/menu.webp" alt="Головне меню" /><br />Головне меню</td>
<td width="33%"><img src="docs/uk/set.webp" alt="Налаштування, мова вибирається тут" /><br />Налаштування, мова вибирається тут</td>
<td width="33%"><img src="docs/uk/evil.webp" alt="Графіті намальовано заново" /><br />Графіті намальовано заново</td>
</tr>
</table>

<details>
<summary><b>Ще шість, зі спойлерами</b></summary>

<table>
<tr>
<td width="50%"><img src="docs/uk/poem.webp" alt="Вірш на стіні, у ньому схована загадка" /><br />Вірш на стіні, у ньому схована загадка</td>
<td width="50%"><img src="docs/uk/tiles.webp" alt="Підказка на кахлі" /><br />Підказка на кахлі</td>
</tr>
<tr>
<td width="50%"><img src="docs/uk/trust.webp" alt="Будинок питає, чи довіряєте ви одне одному" /><br />Будинок питає, чи довіряєте ви одне одному</td>
<td width="50%"><img src="docs/uk/tv.webp" alt="Телевізор пропонує пограти" /><br />Телевізор пропонує пограти</td>
</tr>
<tr>
<td width="50%"><img src="docs/uk/scroll.webp" alt="Сувої з історією Беатріс" /><br />Сувої з історією Беатріс</td>
<td width="50%"><img src="docs/uk/theatre.webp" alt="Ляльковий театр" /><br />Ляльковий театр</td>
</tr>
</table>

</details>

## Встановлення

1. Закрий гру.
2. У бібліотеці Steam: права кнопка на грі, **Керування**, **Переглянути локальні файли**.
3. Розпакуй весь вміст архіву в ту теку, де лежить `We Escaped a Twisted Game.exe`.
4. Запусти гру через Steam. Перший запуск довгий, до кількох хвилин: гра готує файли для мода. Не закривай її.

Має вийти так:

```
We Escaped a Twisted Game
├─ We Escaped a Twisted Game.exe
├─ BepInEx                 завантажувач, у ньому й мод
├─ dotnet
├─ winhttp.dll
├─ doorstop_config.ini
└─ .doorstop_version
```

**Мова** береться з твоєї системи. Змінити можна в грі: **Налаштування**, **Графіка**, **Мова / Language**.

**Як прибрати.** Видали з теки гри `BepInEx`, `dotnet`, `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version` і `UKR_RU_by_Siafu.txt`. Файли самої гри мод не змінює.

## Якщо щось не так

| Що сталося | Що зробити |
|---|---|
| Гра лишилася англійською | Перевір, що `winhttp.dll` і тека `BepInEx` лежать поруч із `We Escaped a Twisted Game.exe`, а не в окремій теці. Потім глянь мову в налаштуваннях гри |
| Перший запуск триває дуже довго | Так і має бути, далі гра стартує як зазвичай |
| Після оновлення гри мод не працює | Напиши, подивлюся |
| Знайшлася помилка в перекладі | Напиши, у якій кімнаті, і додай знімок екрана. Розв'язки загадок ховай під спойлер |

Писати можна в [Issues](https://github.com/Siafu8/twisted-game-ukr-ru/issues) або в коментарях до [посібника](https://steamcommunity.com/sharedfiles/filedetails/?id=3862423871).

**Ще не перевірено:** повне проходження вдвох, Linux і Steam Deck.

## Як це працює

Мод підміняє текст тільки в ту мить, коли гра його малює. Усередині вона й далі бачить англійські рядки, тому коди, загадки та мережа не змінюються.

| Тека | Що всередині |
|---|---|
| [`translation/texts.txt`](translation/texts.txt) | Усі тексти: англійська, російська, українська. Там є й відповіді |
| [`translation/letters.txt`](translation/letters.txt) | Літери для загадки з віршем |
| [`fonts/`](fonts) | Шрифти мода |
| [`pictures/`](pictures) | Перемальовані картинки |
| [`src/`](src) | Код мода на C# |
| [`tools/build.sh`](tools/build.sh) | Збирає теку мода |

Щоб зібрати мод самостійно, потрібні Git Bash, [.NET SDK](https://dotnet.microsoft.com/download) і гра, яку вже запускали з модом:

```bash
bash tools/build.sh "D:/Steam/steamapps/common/We Escaped a Twisted Game/We Escaped a Twisted Game"
```

Теку `build/UKR_RU_by_Siafu` скопіюй поверх `BepInEx/plugins/UKR_RU_by_Siafu`.

## Ліцензії

- Завантажувач: [BepInEx](https://github.com/BepInEx/BepInEx) 6, LGPL-2.1.
- Великі літери SiafuCapitals зроблено з частин шрифту Cinzel, SIL OFL 1.1, текст у [`fonts/OFL.txt`](fonts/OFL.txt).
- SiafuBlood і SiafuScratch намальовано для цього мода.

Мод неофіційний і не пов'язаний з Deluded Games. Сама гра та її зображення належать авторам.

Зроблено [Siafu](https://github.com/Siafu8).
