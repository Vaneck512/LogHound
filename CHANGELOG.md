# LogHound 1.0.0

## Добавлено

- Пример журнала HTTP-запросов `access.log`. [PR #2](https://github.com/Vaneck512/LogHound/pull/2)
- Дополнительный тестовый файл `log_test_2222`. [PR #3](https://github.com/Vaneck512/LogHound/pull/3)
- Модель записи журнала и парсер HTTP-запросов. [PR #8](https://github.com/Vaneck512/LogHound/pull/8)
- Тесты парсера журнала. [PR #9](https://github.com/Vaneck512/LogHound/pull/9)
- CLI с подсчётом разобранных и пропущенных строк. [PR #11](https://github.com/Vaneck512/LogHound/pull/11)
- Детектор неудачных запросов по IP и временному окну. [PR #20](https://github.com/Vaneck512/LogHound/pull/20)
- Тесты детектора неудачных запросов. [PR #21](https://github.com/Vaneck512/LogHound/pull/21)
- Сохранение находок в CSV через `--report`. [PR #23](https://github.com/Vaneck512/LogHound/pull/23)
- Генератор тестовых журналов HTTP-запросов. [PR #24](https://github.com/Vaneck512/LogHound/pull/24)
- Режим `scan` для поиска запросов к разным путям, вернувших 404. [Задача #17](https://github.com/Vaneck512/LogHound/issues/17)
- Вывод находок в JSON через `--format json`. [Задача #18](https://github.com/Vaneck512/LogHound/issues/18)
- Журнал изменений версии 1.0.0. [Задача #19](https://github.com/Vaneck512/LogHound/issues/19)

## Исправлено

—

## Изменено

- В README указаны команды сборки, запуска и тестирования. [PR #10](https://github.com/Vaneck512/LogHound/pull/10)
- В CLI добавлены настройки фильтра по HTTP-кодам, порога и временного окна для поиска неудачных запросов. [PR #22](https://github.com/Vaneck512/LogHound/pull/22)
