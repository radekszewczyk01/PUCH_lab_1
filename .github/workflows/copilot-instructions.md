# Wytyczne dla GitHub Copilot w tym repozytorium

## Architektura projektu
- Projekt backendowy to API w ASP.NET Core z architekturą trójwarstwową (Kontrolery, Usługi, Repozytoria).
- Używamy wstrzykiwania zależności (DI) do rejestrowania serwisów.
- Frontend to aplikacja w Blazor WebAssembly.
- Komunikacja między frontendem a backendem odbywa się przez REST API.

## Konwencje kodu (.NET/C#)
- Używaj PascalCase dla nazw klas, metod i właściwości.
- Używaj camelCase dla zmiennych lokalnych i parametrów metod.
- Zawsze używaj `async/await` dla operacji asynchronicznych i dodawaj sufiks `Async` do nazw metod (np. `GetDataAsync`).
- Preferuj LINQ do operacji na kolekcjach.
- Unikaj używania `var`, jeśli typ nie jest oczywisty z prawej strony przypisania.

## Zasady CSS
- Używaj metodologii BEM (Block, Element, Modifier) do nazywania klas CSS.
- Nazwy klas pisz małymi literami, rozdzielając słowa myślnikiem (`-`). Na przykład: `.card__title--large`.
- Unikaj używania selektorów ID (`#`) do stylowania.
- Zachowuj porządek właściwości CSS: najpierw pozycjonowanie, potem model pudełkowy, na końcu typografia i wygląd.