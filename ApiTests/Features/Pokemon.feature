@pokeapi
Feature: Енциклопедія покемонів (PokeAPI)
  Як користувач застосунку-енциклопедії
  Я хочу отримувати дані про покемонів через публічний API
  Щоб переглядати їхні характеристики

  @smoke @positive
  Scenario Outline: Отримання покемона за назвою
    When я запитую покемона "<name>"
    Then статус відповіді 200
    And ідентифікатор покемона <id>
    And покемон має тип "<type>"

    Examples:
      | name       | id | type     |
      | pikachu    | 25 | electric |
      | bulbasaur  | 1  | grass    |
      | charmander | 4  | fire     |
      | squirtle   | 7  | water    |

  @positive
  Scenario: Отримання покемона за ідентифікатором
    When я запитую покемона з ідентифікатором 25
    Then статус відповіді 200
    And назва покемона "pikachu"

  @positive
  Scenario: Посторінкове отримання списку покемонів
    When я запитую список покемонів з лімітом 5
    Then статус відповіді 200
    And у відповіді 5 покемонів
    And загальна кількість покемонів більша за 1000

  @positive
  Scenario: Отримання покемонів певного типу
    When я запитую тип покемонів "fire"
    Then статус відповіді 200
    And до цього типу належить покемон "charmander"

  @negative
  Scenario: Запит неіснуючого покемона
    When я запитую покемона "not-a-real-pokemon"
    Then статус відповіді 404
