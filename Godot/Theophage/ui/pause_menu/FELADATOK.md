# Pause menü: feladatok

## 1. dolgozat: Esc megállítja a játékot (KÉSZ, 8/9 pont)

- [x] Jelenet sötét háttérrel **(2/3)**: a `Paused` felirat hiányzik, de a fülek miatt már nem kell
- [x] Benne van a `Main` jelenetben **(1/1)**
- [x] Induláskor nem látszik **(1/1)**
- [x] Esc: megjelenik, és megáll a játék **(2/2)**
- [x] Még egy Esc: eltűnik, és folytatódik a játék **(2/2)**

## Szorgalmi: fülek (KÉSZ, +3 pont)

- [x] A három gomb a saját oldalát mutatja, a másik kettőt elrejti

## 2. dolgozat: a játékos adatai (majdnem kész, 8/10 pont)

- [x] 1. Az oldalak középen vannak **(2/2)**
- [x] 2. `Level`, `HP`, `XP` egymás alatt **(2/2)**
- [x] 3. A számok a játékostól jönnek, és mindig frissek **(3/3)**
- [ ] 4. Az XP alatt legyen egy csík, ami mutatja, mennyi van meg a következő szintig. **(0/2)**
- [x] 5. Az elnyelt Fata nevei, vagy `None yet` **(1/1)**

**Szorgalmi (+1 pont):** ha a játékos egyszerre 100 XP-t kap, most csak egy szintet lép. Lépjen annyit, amennyit kell! (`Mc.cs`)

## Szorgalmi: görgetés a rétegek között (KÉSZ, +2 pont)

- [x] Görgővel vált a három réteg között

## 3. dolgozat: kattintás (MOST EZ JÖN, 10 pont)

- [ ] 1. Ha egy fegyverre kattintasz, jelenjen meg a neve és a buffjai. (`MiddleLayout.cs`) **(4 pont)**
- [ ] 2. Ha egy másik fegyverre kattintasz, annak az adatai legyenek ott. **(2 pont)**
- [ ] 3. Ha egy skillre kattintasz, jelenjen meg a neve. (`SkillButton.cs`) **(4 pont)**

## Később

- 4. Skill tree: node adatok (abstract class)
- 5. Skill tree: feloldás pontokért
