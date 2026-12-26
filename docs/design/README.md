# Time2Pay: design

Approved on 26.12.2026, not implemented in the web app yet.

- [all-screens.html](all-screens.html): every screen as HTML and CSS, the source for exact sizes and spacing. Open it in a browser.
- [screens](screens): the same screens as pictures. `00` is the style sheet, `01`–`08` are desktop, `11`–`17` are phone.
- [logo](logo): the logo in every size the web app and Keycloak need.
- [Figma](https://www.figma.com/design/I4HuFRSWv5vn2cEERzPpJi), page «Версія 3». It does not have the final logo yet.

The sign-in and registration screens are for the Keycloak theme, not for the web app.

![Month overview](screens/04-month-overview.png)

## Rules

- The app has two languages, Ukrainian and English. Every label, message and other text on the screens needs both versions. The screens here show only the Ukrainian one.
- Dark theme. Font: JetBrains Mono for all text. Its Figma version has no `₴`, so that sign uses Golos Text there.
- Hours are indigo, money is coral. No green.
- The main card of a page is a coral gradient with cream numbers.
- The background is a sunset. Its mountain ridges follow the hours worked per month. It is large on sign-in and registration and a strip at the top of the other screens.
- Calendar cells are plain and show the hours and the money of the day.
- Wording is businesslike: «До виплати», not «Вам винні».
- The monthly goal is optional.

## Colours

| Use                              | Main      | Text      | Background |
|----------------------------------|-----------|-----------|------------|
| Hours, selected items            | `#6366F1` | `#B4BCFF` | `#2B2850`  |
| Money                            | `#E8694F` | `#FFB199` | `#4A251F`  |
| Vacation                         | `#38BDF8` | `#7DD3FC` | `#19303F`  |
| Sick leave, warnings             | `#F59E0B` | `#FBBF24` | `#3A2C17`  |
| Errors, deletion                 | `#FF6B93` | `#FF6B93` | `#431A2B`  |
| Day off                          | `#8F8090` |           |            |

| Use                                      | Colour                                                             |
|------------------------------------------|--------------------------------------------------------------------|
| Page / side menu / card                  | `#0F0C12` / `#140F18` / `#1A1418`                                  |
| Calendar day / highlight                 | `#261D26` / `#382A36`                                              |
| Line / field border                      | `#3A2C37` / `#7F6C7A`                                              |
| Text / secondary text / weekend dates    | `#F6F1F4` / `#B8A9B4` / `#9C8C98`                                  |
| Main button, its text                    | `#5B5EEC`, `#FFFFFF`                                               |
| Main card                                | `linear-gradient(120deg, #8A3526 0%, #2A1A20 85%)`, border `#B4543F` |
| Number / label on the main card          | `#FFF1E6` / `#F0CFC6`                                              |

## Logo

The 2 turns from the colour of hours into the colour of money: time at work becomes pay.

| Use                             | File                                                     |
|---------------------------------|----------------------------------------------------------|
| Browser tab                     | `favicon.ico` (16, 32, 48), `favicon.svg`                |
| iPhone, iPad                    | `apple-touch-icon.png` (180)                             |
| Installed app                   | `icon-192.png`, `icon-512.png`, `icon-maskable-512.png` (Android) |
| Menu, sign-in, emails           | `logo-dark-theme`, `logo-light-theme` (SVG and PNG)      |
| Sign without the name           | `mark.svg`                                               |
| One colour, for print           | `mark-white.svg`, `mark-black.svg`                       |
| Link preview in messengers      | `og-image.png` (1200 × 630)                              |
