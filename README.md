# Projekty: Programowanie równoległe w C#

Repozytorium zawiera dwa projekty demonstracyjne związane z programowaniem współbieżnym i równoległym w C#.

---

## 1. Mnożenie macierzy – Parallel vs Threads

### Opis
Projekt porównuje wydajność dwóch podejść do równoległego obliczania mnożenia macierzy:
- `Parallel.For` (Task Parallel Library)
- ręczne zarządzanie wątkami (`Thread`)

### Funkcjonalność
- Generowanie losowych macierzy NxN
- Mnożenie macierzy dwoma metodami:
  - równoległa (`Parallel.For`)
  - wielowątkowa (`Thread`)
- Pomiar czasu wykonania
- Porównanie wydajności dla różnych liczby wątków

### Parametry testów
- Rozmiar macierzy: 200, 500, 1000
- Liczba wątków: 1, 2, 4, 8, 10, 12
- Liczba powtórzeń: 10

---

### Wyniki pomiarów (średni czas w ms)

#### Parallel
| Wątki | 200 | 500 | 1000 |
|------|----|----|------|
| 1    | 24 | 375 | 2939 |
| 2    | 12 | 185 | 1500 |
| 4    | 6  | 106 | 868  |
| 8    | 5  | 80  | 655  |
| 10   | 4  | 73  | 594  |
| 12   | 5  | 74  | 598  |

#### Thread
| Wątki | 200 | 500 | 1000 |
|------|----|----|------|
| 1    | 24 | 367 | 2998 |
| 2    | 12 | 182 | 1527 |
| 4    | 8  | 106 | 886  |
| 8    | 6  | 82  | 670  |
| 10   | 5  | 76  | 623  |
| 12   | 6  | 78  | 615  |

---

### Wniosek

Zwiększanie liczby wątków poprawia wydajność tylko do pewnego momentu (około liczby rdzeni procesora). Po jego przekroczeniu dalszy wzrost liczby wątków nie daje już zauważalnych korzyści.

Metoda `Parallel.For` działa szybciej niż ręczne zarządzanie wątkami (`Thread`), ponieważ lepiej wykorzystuje dostępne zasoby i ma mniejszy narzut zarządzania zadaniami.

Przy większych rozmiarach danych różnice wydajności między podejściami stają się bardziej widoczne, ale nadal obowiązuje ograniczenie wynikające z możliwości sprzętu.
---

## 2. Przetwarzanie obrazów – GUI + równoległość

### Opis
Aplikacja GUI umożliwiająca przetwarzanie obrazu z wykorzystaniem równoległego wykonywania filtrów.

### Technologie
- Avalonia UI
- ImageSharp
- Parallel.Invoke

### Funkcjonalność
- Wczytywanie obrazu z dysku
- Równoległe zastosowanie filtrów:
  - Negative
  - Grayscale
  - Threshold
  - Mirror
- Wyświetlanie wyników w GUI

### Równoległość
Każdy filtr wykonywany jest równolegle przy użyciu `Parallel.Invoke`.

---
