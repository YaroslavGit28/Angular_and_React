# JWT-аутентификация для Web API

## Описание проекта

Учебный проект ASP.NET Core Web API, реализующий регистрацию
пользователей, аутентификацию через JWT-токен и защиту закрытых
эндпоинтов.

Проект выполнен по заданию:

-   регистрация пользователя;
-   хеширование пароля;
-   авторизация по JWT;
-   получение профиля только с валидным токеном;
-   хранение пользователей в памяти приложения.

## Используемые технологии

-   C#;
-   ASP.NET Core Web API (.NET 8);
-   JWT Bearer Authentication;
-   BCrypt.Net;
-   Swagger;
-   In-memory хранение пользователей.

## Установка и запуск

Клонировать проект:

``` bash
git clone <repository>
```

Перейти в папку:

``` bash
cd JwtAuthApi
```

Установить зависимости:

``` bash
dotnet restore
```

Запустить:

``` bash
dotnet run
```

Swagger доступен:

    http://localhost:5135/swagger

## API

### Регистрация

POST

    /api/auth/register

Пример:

``` json
{
  "email":"test@mail.com",
  "password":"123456"
}
```

### Авторизация

POST

    /api/auth/login

Ответ:

``` json
{
  "token":"JWT_TOKEN"
}
```

### Профиль

GET

    /api/profile

Требуется:

    Authorization: Bearer TOKEN

Ответ:

``` json
{
  "email":"test@mail.com"
}
```

## Проверки

-   Без токена профиль возвращает 401.
-   С валидным JWT возвращается 200.
-   Неверный пароль возвращает 401.
