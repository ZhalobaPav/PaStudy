/** Значення живуть у src/base_styles/tokens.scss. Стандартної палітри Tailwind немає навмисно. */
const colors = {
  transparent: 'transparent',
  current: 'currentColor',
  ink: 'var(--ink)',
  muted: 'var(--muted)',
  line: 'var(--line)',
  field: 'var(--field)',
  paper: 'var(--paper)',
  tint: 'var(--tint)',
  primary: {
    DEFAULT: 'var(--primary)',
    dark: 'var(--primary-dark)',
    tint: 'var(--primary-tint)',
  },
  good: { DEFAULT: 'var(--good)', tint: 'var(--good-tint)' },
  bad: { DEFAULT: 'var(--bad)', tint: 'var(--bad-tint)' },
  wait: { DEFAULT: 'var(--wait)', tint: 'var(--wait-tint)' },
};

/** @type {import('tailwindcss').Config} */
module.exports = {
  content: ['./src/**/*.{html,ts}'],
  theme: {
    colors,
    borderColor: { ...colors, DEFAULT: 'var(--line)' },
    borderRadius: {
      none: '0',
      DEFAULT: 'var(--r)',
      lg: 'var(--r-lg)',
      full: '9999px',
    },
    boxShadow: { none: 'none', DEFAULT: 'var(--shadow)' },
    fontFamily: { sans: 'var(--text)', head: 'var(--head)' },
    fontSize: {
      sm: 'var(--t-sm)',
      base: 'var(--t)',
      md: 'var(--t-md)',
      lg: 'var(--t-lg)',
      xl: 'var(--t-xl)',
    },
    extend: {},
  },
  plugins: [],
};
