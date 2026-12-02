@booking
Feature: Керування бронюваннями готелю (Restful Booker API)
  Як адміністратор готелю
  Я хочу створювати, переглядати, змінювати та видаляти бронювання через API
  Щоб керувати бронюваннями гостей

  Background:
    Given сервіс бронювань доступний

  #авторизація: post /auth

  @smoke @positive @auth
  Scenario: Отримання токена адміністратором
    When я авторизуюся з логіном "admin" та паролем "password123"
    Then статус відповіді 200
    And відповідь містить токен авторизації

  @negative @auth
  Scenario: Авторизація з неправильним паролем
    When я авторизуюся з логіном "admin" та паролем "wrong-password"
    Then статус відповіді 200
    And відповідь містить причину відмови "Bad credentials"

  #create: post /booking

  @smoke @positive @create
  Scenario Outline: Створення нового бронювання
    Given підготовлено дані бронювання для гостя "<firstname>" "<lastname>" на суму <totalprice> з депозитом <depositpaid>
    When я створюю бронювання
    Then статус відповіді 200
    And відповідь містить ідентифікатор нового бронювання
    And створене бронювання містить надіслані дані

    Examples:
      | firstname | lastname   | totalprice | depositpaid |
      | Denys     | Moroz      | 1500       | true        |
      | Olena     | Kovalenko  | 820        | false       |
      | Taras     | Shevchenko | 99         | true        |

  #read: get /booking, get /booking/{id}

  @smoke @positive @read
  Scenario: Отримання списку всіх бронювань
    When я запитую список усіх бронювань
    Then статус відповіді 200
    And список бронювань не порожній

  @positive @read
  Scenario: Отримання бронювання за ідентифікатором
    Given існує бронювання
    When я запитую це бронювання
    Then статус відповіді 200
    And бронювання у відповіді збігається з очікуваним

  @negative @read
  Scenario: Отримання неіснуючого бронювання
    When я запитую бронювання з ідентифікатором 999999999
    Then статус відповіді 404

  #update: put /booking/{id}

  @positive @update
  Scenario: Повне оновлення бронювання
    Given існує бронювання
    And я авторизований як адміністратор
    When я повністю оновлюю бронювання новими даними
    Then статус відповіді 200
    And бронювання у відповіді збігається з очікуваним

  @negative @update
  Scenario: Повне оновлення бронювання без токена
    Given існує бронювання
    When я повністю оновлюю бронювання новими даними без авторизації
    Then статус відповіді 403
    And бронювання не змінилося

  #partial update: patch /booking/{id}

  @positive @patch
  Scenario: Часткове оновлення бронювання
    Given існує бронювання
    And я авторизований як адміністратор
    When я змінюю лише прізвище гостя на "Petrenko"
    Then статус відповіді 200
    And бронювання у відповіді збігається з очікуваним

  #delete: delete /booking/{id}

  @positive @delete
  Scenario: Видалення бронювання
    Given існує бронювання
    And я авторизований як адміністратор
    When я видаляю бронювання
    Then статус відповіді 201
    And бронювання більше не існує

  @negative @delete
  Scenario: Видалення бронювання без токена
    Given існує бронювання
    When я видаляю бронювання без авторизації
    Then статус відповіді 403
    And бронювання не змінилося
