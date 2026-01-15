# TestApp1
Имеется некий сервер, принимающий запросы по протоколу HTTP с Basic-аутентификацией.
Для всех запросов используется один общий endpoint.

Сервер всегда возвращает ответ с кодом 200, если запрос был выполнен (даже
если тело запроса некорректно). В случае ошибки тело ответа будет содержать
поля Success = false и ErrorMessage с описанием текста ошибки.

Требуется написать библиотеку (компилируемую в файл вида <название>.dll),
которая должна выполнять следующие задачи:

1. Отправлять на сервер Запрос №1, парсить ответ (при условии, что сервер
вернул Success = true) и возвращать массив Блюд.

3. Отправлять на сервер Запрос №2, в котором передавать Заказ.

Сущности Блюдо и Заказ требуется предварительно описать в виде классов.

Каждую задачу должен решать отдельный метод.

Название метода, список параметров и тип возвращаемого значения Исполнитель определяет самостоятельно.

Допускается использование популярных библиотек для работы с JSON.

## Clone:

Clone this repo to your local machine using: https://github.com/MaxIvanov8/StartUpAppsViewer

## Visual Studio Build

Build .sln using Visual Studio.

## Prerequisites
Have Visual Studio 2015 or newer installed.

## Verify Installation
You can verify the project builds correctly from Visual Studio using Build -> Build Solution.

## Translations
This project can be translated into Russian.

## Support
If you are having issues, please let me know.

## Author

MaxIvanov: https://github.com/MaxIvanov8
