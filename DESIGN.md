# Design System

## Mood

A sunlit desk on a quiet Sunday — one ledger, a sharp pencil, silence. The UI is a calm tool, not a storefront. Money is plain text: legible numbers, consistent formatting, no ornament.

## Color Strategy

Restrained: tinted neutrals, one accent. The brand anchor (red, hue ~355°) appears only where it means something — primary actions, current selection, chart emphasis.

- Page background: near-white, red-tinted hair (`oklch(0.975 0.003 355)`)
- Surfaces: crisp white (`oklch(0.995 0.001 355)`)
- Sidebar / secondary layer: slightly deeper neutral (`oklch(0.955 0.004 355)`)
- Ink: warm-black, red-tinted (`oklch(0.165 0.012 355)`)
- Brand: confident carmine (`oklch(0.55 0.19 355)`) — white text on all saturated fills (Helmholtz–Kohlrausch: even mid-luminance saturated fills take white text)
- Text-on-brand, muted text, placeholders: all ≥ 4.5:1 against their backgrounds
- Danger resolves as a red-orange (`oklch(0.52 0.21 27)`), distinct from brand so destructive intent never reads as primary action

Banned: navy/gold, gradient buttons, cream-on-brown, AI-purple, rainbow category ramps — and any my-palette-as-stripes swatch collage.

## Typography

One family, system stack (kept at default; zero font downloads):

```
font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif;
```

- Scale in rem (16 → 15px base for density): 13 / 15 / 17 / 20 / 22px; page titles 22px semibold
- Body 15px at 1.6; tables and forms 14px
- Numbers: `font-variant-numeric: tabular-nums` everywhere money appears
- No uppercase tracked eyebrows; section labels are sentence-case small muted text
- Measure: forms and cards capped (~560px) so they never stretch full width

## Layout

- Desktop: fixed 236px sidebar (secondary neutral layer, right border) + main column. Content padded 2.5rem, max-width cozy (~1100px)
- Mobile (<992px): sidebar hides; slim top bar with brand + collapse menu
- Page header pattern: title + one-line description; actions align right
- Cards: 1px border + hair shadow (0 1px 2px @ 4% ink), radius 10px — calm, not floating glass

## Components

- Button primary: brand fill → white 600 text; hover darkens; focus ring 3px brand @ 35%
- Button neutral: transparent, 1px border, ink text; hover surface tint
- Button destructive: danger fill → white text
- Tables: dense (14px), borderless cells with hairline row borders, no header tint — a bottom border on the header row does the job; hover = 3% brand wash; total row semibold top border
- Forms: 14px inputs, 1px border, radius 8px, focus = brand border + ring; labels 13px medium; validation errors in danger with icon
- Stat cards: label (small, muted, sentence case) + value (20px, 650, tabular) — no hero digits
- Empty states: centered, explain the next step, one in-context primary action
- Auth pages: standalone shell — centered 400px card on the page background, brand mark up top, no sidebar

## Charts

Chart.js colors are a restrained editorial ramp — brand carmine first, then quiet desaturated complements (never a full rainbow):

`#C63E46 #DD8078 #E2AC7B #9DB08A #7FA0B5 #A98BB5`

Bar/trend: single brand fill, hairline grid, currency tick formatting, generous top padding. Doughnut: legend as type list at the bottom, tooltips currency-formatted.

## Motion & States

- Transitions ≤ 140ms, ease-out, only on interaction (color, background, border)
- `prefers-reduced-motion: reduce` kills all transitions
- Every interactive element: hover, active, keyboard focus (visible ring), disabled (45% opacity, no shadow)

## Accessibility

- WCAG AA everywhere, including placeholders and muted labels (muted text is L ≤ 0.47)
- Keyboard: nav order matches visual order; skip link to main content
- Form errors: `role="alert"`, associated with inputs, plus visible validation summary

## Design System Regrets

We deliberately do not build: dark mode, charts beyond category/trend, animations beyond state transitions, icon sets beyond the handful of inline SVGs in the sidebar, print styles, customizable themes.