# UI Design - Neon Clinical

## Vision

A high-contrast, neon clinical interface that feels precise and focused. The UI should feel like a medical instrument panel: clean, minimal, and confident. The background stays dark to protect the eyes, while teal and lime accents guide attention.

## Palette

- Background: #0B1114
- Surface: #11171C
- Panel: #0F171C
- Accent (teal): #4EF2D8
- Accent (lime): #9BFF6A
- Text: #EAF3F5
- Muted text: #9FB1BA
- Lines: rgba(78, 242, 216, 0.18)

## Typography

- Display: Chakra Petch (headings, buttons)
- Body: Atkinson Hyperlegible (paragraphs, labels)
- Letter spacing: slightly expanded for headings and overline labels to reinforce the clinical tone

## Layout Rules

- Mobile-first at 375px width.
- Touch targets minimum 44x44.
- Use generous vertical spacing and clear section grouping.
- Cards have 18px radius with thin neon borders and subtle glow.
- Drawer navigation is always hierarchical: Dashboard -> Session -> Progress.

## Motion Cues

- Subtle pulse for the status dot in the app bar.
- Staggered entrance for navigation links.
- Soft floating ambient orbs in the background.

## Component Notes

- App bar: translucent, blurred, with a neon divider line.
- Drawer: matte background with thin neon border.
- Cards: translucent layers with gradients that hint at depth, not gloss.
- Charts: minimalist placeholder lines with neon gradients.
- Calibration: make good-hand selection and progress state obvious with a single primary action.

## Accessibility

- Maintain high contrast for text vs background.
- Avoid relying on color alone to communicate status.
- Preserve readable line lengths and avoid dense blocks of text.
